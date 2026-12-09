using System.Collections.Generic;
using System.Linq; 

namespace Zaaw_Prog_w2
{
    public class InstancePDP
    {
        public List<int> D { get; set; } 

        public List<int> P_OptimalOrKnownSource { get; private set; }
        public int M_OptimalOrKnownSourceSize { get; private set; }
        public int M_EstimatedOptimalAfterErrors { get; private set; }

        public InstancePDP()
        {
            D = new List<int>();
            P_OptimalOrKnownSource = new List<int>();
            M_OptimalOrKnownSourceSize = 0;
            M_EstimatedOptimalAfterErrors = -1;
        }

        public void SetOriginalSolutionInfo(List<int> p_opt, int m_opt_estimated)
        {
            P_OptimalOrKnownSource = new List<int>(p_opt); //kopia listy
            M_OptimalOrKnownSourceSize = p_opt.Count; //spojnosc
            M_EstimatedOptimalAfterErrors = m_opt_estimated;
        }

        public void InvalidateOriginalSolutionInfo()
        {
            P_OptimalOrKnownSource.Clear();
            M_OptimalOrKnownSourceSize = 0;
            M_EstimatedOptimalAfterErrors = -1;
        }

        public void SortD()
        {
            if (D != null)
            {
                D.Sort();
            }
        }

        public static InstancePDP CreateEmptyForUserFill()
        {
            var instance = new InstancePDP();
            instance.InvalidateOriginalSolutionInfo();
            return instance;
        }
    }
}