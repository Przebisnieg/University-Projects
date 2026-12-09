using System;
using System.Collections.Generic;
using System.Linq;
using Zaaw_Prog_w2;

namespace Zaaw_Prog_w2 
{ 
    public class InstanceGeneratorPDP
    {
        private Random _random = new Random();

        public static List<int> CalculateDifferencesList(IEnumerable<int> pSet)
        {
            var pList = pSet.OrderBy(x => x).ToList();
            var differences = new List<int>();
            for (int i = 0; i < pList.Count; i++)
            {
                for (int j = i + 1; j < pList.Count; j++)
                {
                    int diff = Math.Abs(pList[j] - pList[i]);
                    if (diff > 0)
                    {
                        differences.Add(diff);
                    }
                }
            }
            differences.Sort();
            return differences;
        }

        public InstancePDP GenerateInstance(int m_target_for_P_opt, int max_value_in_P_opt, int num_errors, double prob_add_error = 0.5)
        {
            if (m_target_for_P_opt <= 0)
                throw new ArgumentException(" Rozmiar P_opt (m_target_for_P_opt) musi być dodatni", nameof(m_target_for_P_opt));
            if (m_target_for_P_opt == 1 && max_value_in_P_opt < 0)
                max_value_in_P_opt = 0;
            else if (m_target_for_P_opt > 1 && max_value_in_P_opt < m_target_for_P_opt - 1)
                throw new ArgumentException($"max_value_in_P_opt ({max_value_in_P_opt}) jest za mała, nie mozna zrobić {m_target_for_P_opt} unikalnych punktów w P_opt. Minimum: {m_target_for_P_opt - 1}.", nameof(max_value_in_P_opt));

            var instance = new InstancePDP();
            var p_opt_set = new SortedSet<int> { 0 };

            //gen p_opt, unikalne, losowo.albo od 1+
            if (m_target_for_P_opt > 1)
            {
                int attempts = 0;
                const int maxAttemptsPerPoint = 200;
                while (p_opt_set.Count < m_target_for_P_opt && attempts < m_target_for_P_opt * maxAttemptsPerPoint)
                {
                    p_opt_set.Add(_random.Next(1, max_value_in_P_opt + 1));
                    attempts++;
                }
                if (p_opt_set.Count < m_target_for_P_opt)
                {
                    for (int val = 1; val <= max_value_in_P_opt && p_opt_set.Count < m_target_for_P_opt; ++val)
                    {
                        p_opt_set.Add(val);
                    }
                }
                if (p_opt_set.Count < m_target_for_P_opt)
                    throw new InvalidOperationException($"Blad generowania P_opt. Zwiększ max_value_in_P_opt.");
            }

            List<int> p_opt_list = p_opt_set.ToList();
            int m_opt_actual = p_opt_list.Count;

            List<int> d_ideal = CalculateDifferencesList(p_opt_list); //wywolanie gen D - roznic
            List<int> d_final = new List<int>(d_ideal);
            int added_elements_due_to_errors = 0;

            int current_max_d_val = 0;
            if (d_final.Any()) current_max_d_val = d_final.Max(); //max z d_final
            else if (p_opt_list.Any() && p_opt_list.Max() > 0) current_max_d_val = p_opt_list.Max();
            else current_max_d_val = Math.Max(10, max_value_in_P_opt / 2);
            if (current_max_d_val == 0) current_max_d_val = 10;

            //bledy 50/50
            for (int i = 0; i < num_errors; i++)
            {
                bool can_change = d_final.Any();
                bool perform_add = _random.NextDouble() < prob_add_error;

                if (perform_add || !can_change)//dod
                {
                    int val_to_add = _random.Next(1, current_max_d_val + (int)(current_max_d_val * 0.3) + 5);
                    d_final.Add(val_to_add);
                    added_elements_due_to_errors++;
                    if (val_to_add > current_max_d_val) current_max_d_val = val_to_add;//nowe max?
                }
                else
                {
                    int index_to_change = _random.Next(d_final.Count);//zmiana
                    int old_val = d_final[index_to_change];
                    int new_val;
                    int change_attempts = 0;
                    do
                    {
                        if (_random.Next(2) == 0 && old_val > 1)//op 1 - mala zmiana
                        {
                            int delta = _random.Next(1, Math.Max(2, (int)(old_val * 0.5)) + 1);
                            new_val = (_random.Next(2) == 0) ? (old_val - delta) : (old_val + delta);
                        }
                        else//op 2 - duza zmiana
                        {
                            new_val = _random.Next(1, current_max_d_val + (int)(current_max_d_val * 0.3) + 5);
                        }
                        if (new_val <= 0) new_val = old_val + _random.Next(1, 5);
                        change_attempts++;
                    } while (new_val == old_val && change_attempts < 10);//inna wartosc

                    if (new_val == old_val) new_val++;//+1
                    if (new_val <= 0) new_val = 1;

                    d_final[index_to_change] = new_val;
                    if (new_val > current_max_d_val) current_max_d_val = new_val;
                }
            }

            if (!d_final.Any())
            {
                int val_to_add = _random.Next(1, Math.Max(10, max_value_in_P_opt > 0 ? max_value_in_P_opt / 2 : 10));
                d_final.Add(val_to_add);
                if (m_opt_actual == 1 && added_elements_due_to_errors == 0)
                {
                    m_opt_actual = 2;
                }
                else
                {
                    added_elements_due_to_errors++;
                }
            }

            d_final.Sort();
            instance.D = d_final;

            int estimated_m_opt = m_opt_actual + added_elements_due_to_errors;//nowe m
            instance.SetOriginalSolutionInfo(p_opt_list, estimated_m_opt);

            return instance;
        }
    }
}