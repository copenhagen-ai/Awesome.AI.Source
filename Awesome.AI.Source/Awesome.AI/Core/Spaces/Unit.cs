using Awesome.AI.Common;
using Awesome.AI.Core.Internals;
using Awesome.AI.CoreSystems;
using Awesome.AI.Interfaces;
using Awesome.AI.Source.Awesome.AI.Core.Internals;
using Awesome.AI.Variables;
using System.Diagnostics.Metrics;
using static Awesome.AI.Variables.Enums;

namespace Awesome.AI.Core.Spaces
{
    public class UNIT
    {
        /*
         * maybe later there will be other types, like: SOUND, IMAGE, VIDEO
         * */

        public Ticket ticket { get; set; }
        private UNITTYPE unit_type { get; set; }
        public LONGTYPE ld_type { get; set; }
        public DateTime created { get; set; }
        public string guid { get; set; }
        
        public double credits { get; set; }
        
        public double reward { get; set; }

        private TheMind mind;
        private UNIT() { }
        public UNIT(TheMind mind)
        {
            this.mind = mind;
        }

        private Dictionary<string, double> base_props = new Dictionary<string, double>();        
        public double UIget(string ax) => IsIDLE() ? 50.0 : base_props[ax];
        public void UIset(string ax, double val) => base_props[ax] = val;
        
        private double h_index { get; set; }
        public double HIget() => IsIDLE() ? 50.0 : h_index;
        public void HIset(double val) => h_index = val;

        private string data { get; set; }//data
        public string Data
        {
            get
            {
                if (data != "DATA" && data != CONST.QUICK)
                    return data;

                switch (data)
                {
                    case "DATA":
                        string sub = mind.hub.GetSubject(this);

                        if (sub == "init")
                            return "";

                        //double _i = mind.mech.ms.vv_sym_100.Norm0VV(mind);
                        double _i = mind.mood.res_norm;
                        string idx = $"{_i.Index(mind)}";

                        Lookup lookup = new Lookup();

                        string _data = lookup.GetDATA(mind, idx, sub);

                        return _data;
                    case "QUICK":
                        double index = UIget("will");

                        return index < 50.0d ? CONST.Q_YES : CONST.Q_NO;
                    default:
                        throw new Exception("Unit, Data");
                }
            }
            set { data = value; }
        }

        public string Root
        {
            get
            {
                List<UNIT> list = mind.hub.UnitsPerOccupasionc().OrderBy(x => x.created).ToList();

                if (!list.Any())
                    return "";

                int idx = list.IndexOf(this) + 1;
                string res = "_" + mind.hub.GetSubject(this) + idx;

                return res;
            }
        }

        public double Variable
        {
            get
            {
                IMechanics mech = mind.mech;
                double res = 0.0d;
                switch (mech.type)
                {
                    case MECHANICS.CIRCUIT_1_LOW:
                        throw new Exception("UNIT, Variable");
                    case MECHANICS.CIRCUIT_2_LOW:
                        res = UIget("will").LowZero(); break;
                    case MECHANICS.TUGOFWAR_LOW:
                        /*res = (UIget("will").HighZero() + 
                            UIget("conflict").HighZero() + 
                            UIget("commitment").HighZero() + 
                            UIget("adaptation").HighZero() + 
                            UIget("activation").HighZero() + 
                            UIget("influence").HighZero());
                        res = res / 6;*/
                        double upper = 245.0d; //sqrt(60000)

                        res = this.ToVector6D().magnitude;
                        res = mind.calc.Normalize(res, 0.0d, upper, 0.0d, 100.0d);
                        break;
                    case MECHANICS.BALLONHILL_LOW:
                        res = UIget("will").LowZero(); break;
                    default: throw new Exception("UNIT, Variable");
                }

                switch (CONST.transfer)
                {
                    case TRANSFER.NONE: break;
                    case TRANSFER.LOGISTIC: res = mind.calc.Logistic(res * 0.1d - 5.0d) * 100.0d; break;
                    case TRANSFER.OTHER: throw new NotImplementedException("Unit, Variable 1");
                    default : throw new Exception("Unit, Variable 2");
                }

                return res;
            }
        }

        public bool IsValid
        {
            get
            {
                switch (mind.bot.validation)
                {
                    case VALIDATION.BOTH:
                        return mind._internal.Valid(this) && mind._external.Valid(this);
                    case VALIDATION.EXTERNAL:
                        return mind._external.Valid(this);
                    case VALIDATION.INTERNAL:
                        return mind._internal.Valid(this);
                    default:
                        throw new Exception("IsValid");
                }
            }
        }

        public static UNIT Create(TheMind mind, string h_guid, double[] index, string data, string ticket, UNITTYPE ut, LONGTYPE lt)
        {
            //make sure some time has gone before creating a new unit
            if (ut != UNITTYPE.QDECISION)
                "hello world!".BusyWait(1, mind);

            DateTime create = DateTime.Now;
            Random rand = new Random();
            Lookup lookup = new Lookup();
            
            UNIT _w = new UNIT() { mind = mind, created = create, guid = h_guid, data = data, unit_type = ut, ld_type = lt };

            int len = data == "IDLE" ? 0 : CONST.AXIS_MAX;

            for (int i = 0; i < len; i++)
                _w.UIset(CONST.AXES[i], index[i]);

            ticket = ticket != "" ? ticket : "NOTICKET";
            _w.ticket = new Ticket(ticket);

            double _r1 = rand.NextDouble();

            _w.reward = 1.0d;
            _w.h_index = _r1 * CONST.MAX_HUBSPACE;

            if (CONST.USE_CREDITS)
                _w.credits = CONST.MAX_CREDIT;

            if (ut == UNITTYPE.JUSTAUNIT)
            {
                mind.memory.Decide(STATE.JUSTRUNNING, CONST.LSUB_SHOULD, CONST.LDAT_LOC_SHOULD, UNITTYPE.LDS, LONGTYPE.LOCATION, TONE.RANDOM);
                mind.memory.Decide(STATE.JUSTRUNNING, CONST.LSUB_WHAT, mind.memory.GetLOCWHAT, UNITTYPE.LDW, LONGTYPE.LOCATION, TONE.HIGH);
                mind.memory.Decide(STATE.JUSTRUNNING, CONST.LSUB_SHOULD, CONST.LDAT_ANS_SHOULD, UNITTYPE.LDS, LONGTYPE.ANSWER, TONE.RANDOM);
                mind.memory.Decide(STATE.JUSTRUNNING, CONST.LSUB_WHAT, mind.memory.GetANSWHAT, UNITTYPE.LDW, LONGTYPE.ANSWER, TONE.LOW);
                mind.memory.Decide(STATE.JUSTRUNNING, CONST.LSUB_SHOULD, CONST.LDAT_ASK_SHOULD, UNITTYPE.LDS, LONGTYPE.ASK, TONE.MID);
            }

            return _w;
        }

        public static UNIT CreateIdle(TheMind mind)
        {
            return Create(mind, "GUID", [-1d, -1d], "IDLE", "NONE", UNITTYPE.IDLE, LONGTYPE.NONE);
        }

        public static UNIT CreateQuick(TheMind mind, string name, double[] dex)
        {
            return Create(mind, "GUID", dex, name, "NONE", UNITTYPE.QDECISION, LONGTYPE.NONE);
        }

        public GPTVector2D ToVector2D()
        {
            return new GPTVector2D(UIget(CONST.AXES[0]), UIget(CONST.AXES[1]), null, null);
        }

        public GPTVector6D ToVector6D()
        {
            return new GPTVector6D(UIget(CONST.AXES[0]), UIget(CONST.AXES[1]), UIget(CONST.AXES[2]), UIget(CONST.AXES[3]), UIget(CONST.AXES[4]), UIget(CONST.AXES[5]));
        }

        public void Update2D(GPTVector2D v_near)
        {
            UpdateTRA();
            UpdateREW();
            UpdateHUB();
            UpdateUNT2D(v_near);
        }

        public void Update6D(GPTVector6D v_near)
        {
            UpdateTRA();
            UpdateREW();
            UpdateHUB();
            UpdateUNT6D(v_near);
        }

        private void UpdateTRA()
        {
            if (IsLONGDECISION())
                return;

            List<UNIT> units = mind.hub.UnitsPerOccupasionc();

            foreach (UNIT unit in units)
            {
                if (unit.guid == this.guid)
                    unit.reward = CONST.DECAY * unit.reward + 1.0d;
                else
                    unit.reward = CONST.DECAY * unit.reward + 0.0d;                    
            }
        }

        private void UpdateREW()
        {
            if (!mind.reward)
                return;

            if (IsLONGDECISION())
                return;

            //reward += 1.0 * trace;

            List<UNIT> units = mind.hub.UnitsPerOccupasionc();

            double max = units.Max(x => x.reward);
            
            foreach (UNIT unit in units)
            {
                if (unit.guid == this.guid)
                    continue;

                double reward_norm = mind.calc.Normalize(reward, 0.0d, max, 0.0d, 1.0d);

                if (reward_norm < CONST.EPSILON1)
                    mind.access.UNITS_REM(false, unit);                
            }
        }

        private void UpdateHUB()
        {
            if (IsLONGDECISION())
                return;

            mind.reward = false;

            List<UNIT> units = mind.hub.UnitsPerOccupasionc();

            string sub = mind.hub.GetSubject(this);

            double index = mind.hub.GetIndex(sub);

            if (index == -1)
                return;

            double max = units.Max(x => x.reward);

            double reward_norm = mind.calc.Normalize(reward, 0.0d, max, 0.0d, 1.0d);

            double effective_gamma = CONST.GAMMA * (1.0d + reward_norm);

            double hi = HIget();
            double ga = HIget() < index ? effective_gamma : -effective_gamma;
            HIset(hi + ga);

            mind.hub.AdjustWeights(sub, effective_gamma * 0.1d);
        }

        private void UpdateUNT2D(GPTVector2D v_near)
        {
            if (mind.STATE == STATE.QUICKDECISION)
                return;

            if (Add2D(v_near))
                return;

            Adjust2D();
        }

        private void UpdateUNT6D(GPTVector6D v_near)
        {
            if (mind.STATE == STATE.QUICKDECISION)
                return;

            if (Add6D(v_near))
                return;

            Adjust6D();
        }

        private bool Add2D(GPTVector2D v_near)
        {
            int axis_count = CONST.AXES.Length;
            Lookup lookup = new Lookup();
            int count_units = mind.access.UNITS_ALL().Count;
            int count_hubs = lookup.CountHUBS(mind.mindtype);

            //double avg_area = (100.0 * 100.0) / count;
            //double avg_radius = Math.Sqrt(avg_area / Math.PI);

            //if (dist < avg_radius)
            //    return false;

            if (count_units > (CONST.MAX_UNITS * count_hubs))
                return false;

            double[] xx = [-1d, -1d];
            double[] yy = [-1d, -1d];

            xx[0] = Math.Clamp(v_near.xx - CONST.ALPHA, CONST.MIN, CONST.MAX);
            xx[1] = Math.Clamp(v_near.xx + CONST.ALPHA, CONST.MIN, CONST.MAX);

            yy[0] = Math.Clamp(v_near.yy - CONST.ALPHA, CONST.MIN, CONST.MAX);
            yy[1] = Math.Clamp(v_near.yy + CONST.ALPHA, CONST.MIN, CONST.MAX);

            double[][] axis = new double[axis_count][];

            axis[0] = xx;
            axis[1] = yy;

            mind.access.UNITS_ADD(this, axis, axis_count);

            return true;
        }

        private bool Add6D(GPTVector6D v_near)
        {
            int axis_count = CONST.AXES.Length;
            Lookup lookup = new Lookup();
            int count_units = mind.access.UNITS_ALL().Count;
            int count_hubs = lookup.CountHUBS(mind.mindtype);

            //double avg_area = (100.0 * 100.0) / count;
            //double avg_radius = Math.Sqrt(avg_area / Math.PI);

            //if (dist < avg_radius)
            //    return false;

            if (count_units > (CONST.MAX_UNITS * count_hubs))
                return false;

            double[] xx = [-1d, -1d];
            double[] yy = [-1d, -1d];
            double[] zz = [-1d, -1d];
            double[] ww = [-1d, -1d];
            double[] vv = [-1d, -1d];
            double[] uu = [-1d, -1d];
            
            xx[0] = Math.Clamp(v_near.xx - CONST.ALPHA, CONST.MIN, CONST.MAX);
            xx[1] = Math.Clamp(v_near.xx + CONST.ALPHA, CONST.MIN, CONST.MAX);

            yy[0] = Math.Clamp(v_near.yy - CONST.ALPHA, CONST.MIN, CONST.MAX);
            yy[1] = Math.Clamp(v_near.yy + CONST.ALPHA, CONST.MIN, CONST.MAX);

            zz[0] = Math.Clamp(v_near.zz - CONST.ALPHA, CONST.MIN, CONST.MAX);
            zz[1] = Math.Clamp(v_near.zz + CONST.ALPHA, CONST.MIN, CONST.MAX);

            ww[0] = Math.Clamp(v_near.ww - CONST.ALPHA, CONST.MIN, CONST.MAX);
            ww[1] = Math.Clamp(v_near.ww + CONST.ALPHA, CONST.MIN, CONST.MAX);

            vv[0] = Math.Clamp(v_near.vv - CONST.ALPHA, CONST.MIN, CONST.MAX);
            vv[1] = Math.Clamp(v_near.vv + CONST.ALPHA, CONST.MIN, CONST.MAX);

            uu[0] = Math.Clamp(v_near.uu - CONST.ALPHA, CONST.MIN, CONST.MAX);
            uu[1] = Math.Clamp(v_near.uu + CONST.ALPHA, CONST.MIN, CONST.MAX);

            double[][] axis = new double[axis_count][];

            axis[0] = xx;
            axis[1] = yy;
            axis[2] = zz;
            axis[3] = ww;
            axis[4] = vv;
            axis[5] = uu;

            mind.access.UNITS_ADD(this, axis, axis_count);

            return true;
        }

        private void Adjust2D()
        {
            double rnd = mind.rand.MyRandomDouble(10)[5];

            GPTVector2D func = new GPTVector2D();
            GPTVector2D vec = ToVector2D();
            int _out = (int)((Down)mind.down).Output(vec);
            GPTVector2D dir = _out < 0 ? vec.Unit().ReverseUnit() : vec.Unit();
            dir = func.Mul(dir, rnd * CONST.ETA);
            GPTVector2D _new = func.Add(vec, dir);

            if (_new.xx <= CONST.MIN) _new.xx = CONST.MIN;
            if (_new.yy >= CONST.MAX) _new.yy = CONST.MAX;

            switch (_new.xx)
            {
                case < CONST.MIN + CONST.MIN: mind.access.UNITS_REM(false, this); break;
                case > CONST.MAX - CONST.MIN: mind.access.UNITS_REM(false, this); break;
                default: UIset("will", _new.xx); return;
            }

            switch (_new.yy)
            {
                case < CONST.MIN + CONST.MIN: mind.access.UNITS_REM(false, this); break;
                case > CONST.MAX - CONST.MIN: mind.access.UNITS_REM(false, this); break;
                default: UIset("conflict", _new.yy); return;
            }
        }

        private void Adjust6D()
        {
            double rnd = mind.rand.MyRandomDouble(10)[5];

            GPTVector6D func6 = new GPTVector6D();
            GPTVector2D vec2 = ToVector2D();
            GPTVector6D vec6 = ToVector6D();
            int _out = (int)((Down)mind.down).Output(vec2);
            GPTVector6D dir = _out < 0 ? vec6.Unit().ReverseUnit() : vec6.Unit();
            dir = func6.Mul(dir, rnd * CONST.ETA);
            GPTVector6D _new = func6.Add(vec6, dir);

            if (_new.xx <= CONST.MIN) _new.xx = CONST.MIN;
            if (_new.yy >= CONST.MAX) _new.yy = CONST.MAX;
            if (_new.zz >= CONST.MAX) _new.zz = CONST.MAX;
            if (_new.ww >= CONST.MAX) _new.ww = CONST.MAX;
            if (_new.vv >= CONST.MAX) _new.vv = CONST.MAX;
            if (_new.uu >= CONST.MAX) _new.uu = CONST.MAX;

            switch (_new.xx)
            {
                case < CONST.MIN + CONST.MIN: mind.access.UNITS_REM(false, this); break;
                case > CONST.MAX - CONST.MIN: mind.access.UNITS_REM(false, this); break;
                default: UIset("will", _new.xx); return;
            }

            switch (_new.yy)
            {
                case < CONST.MIN + CONST.MIN: mind.access.UNITS_REM(false, this); break;
                case > CONST.MAX - CONST.MIN: mind.access.UNITS_REM(false, this); break;
                default: UIset("conflict", _new.yy); return;
            }

            switch (_new.zz)
            {
                case < CONST.MIN + CONST.MIN: mind.access.UNITS_REM(false, this); break;
                case > CONST.MAX - CONST.MIN: mind.access.UNITS_REM(false, this); break;
                default: UIset("commitment", _new.zz); return;
            }

            switch (_new.ww)
            {
                case < CONST.MIN + CONST.MIN: mind.access.UNITS_REM(false, this); break;
                case > CONST.MAX - CONST.MIN: mind.access.UNITS_REM(false, this); break;
                default: UIset("adaptation", _new.ww); return;
            }

            switch (_new.vv)
            {
                case < CONST.MIN + CONST.MIN: mind.access.UNITS_REM(false, this); break;
                case > CONST.MAX - CONST.MIN: mind.access.UNITS_REM(false, this); break;
                default: UIset("activation", _new.vv); return;
            }

            switch (_new.uu)
            {
                case < CONST.MIN + CONST.MIN: mind.access.UNITS_REM(false, this); break;
                case > CONST.MAX - CONST.MIN: mind.access.UNITS_REM(false, this); break;
                default: UIset("influence", _new.uu); return;
            }
        }

        //private void Remove(double near)
        //{
        //    double low = near - CONST.ALPHA;
        //    double high = near + CONST.ALPHA;

        //    mind.access.UNITS_REM(this, low, high);
        //}

        public bool IsUNIT() => unit_type == UNITTYPE.JUSTAUNIT;

        public bool IsIDLE() => unit_type == UNITTYPE.IDLE;

        public bool IsLDS() => unit_type == UNITTYPE.LDS;

        public bool IsLDW() => unit_type == UNITTYPE.LDW;

        public bool IsLONGDECISION() => unit_type == UNITTYPE.LDW || unit_type == UNITTYPE.LDS;

        public bool IsQDECISION() => unit_type == UNITTYPE.QDECISION;
    }
}
