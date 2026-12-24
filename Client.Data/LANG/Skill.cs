using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Client.Data.LANG
{
    // TODO：仍需完善。
    public struct Skill
    {
        public int Id;
        public string Name;

        public int Level;
        public int Damage;
        public int ManaCost;
        public int AGCost;
        public int Distance;
        public int Delay;
        public int ReqEne;
        public int ReqStr;
        public int ReqDex;
        public int ReqVit;
        public int ReqCmd;
        public int ElementalType; // 根据 mulgd 源码，该字段表示元素类型，但当前只出现 0 和 6 两种值。
        public int UseType;
        public int Value1;
        public int BaseSkill;
        public int ReqKillCount;
        public int Status1;
        public int Status2;
        public int Status3;
        public int DW;
        public int DK;
        public int FE;
        public int MG;
        public int DL;
        public int SU;
        public int RF;
        public int GL;
        public int RW;
        public int SL;
        public int GC;
        public int KM;
        public int LM;
        public int IK;
        public int AL; // 炼金术士职业。

        public int Value2;
        public int Value3;
        public int Value4;
        public int Value5;
        public int Value39;
        public int Value40;
        public int Value41;
        public int Value42;
        public int Value43;
        public int Value44;
        public int BuffIcon;
        public int Animation;
        public int Value47;
        public int Value48;
        public int Value49;
        public int Value50;
        public int Value51;
        public int ScalingStat;
        public int ScalingStatValue;
        public int ScalingStat2;
        public int ScalingStat2Value;
        public int ImprintDMG;
        public int Value57;
        public int Value58;
    }
}
