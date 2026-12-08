using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Toolbox.Datas
{
    /// <summary>
    /// Struct for linear equation : A1 * X1 + A2 * X2 + ... + An * Xn = B
    /// </summary>
    public class LinearEquation
    {
        public Dictionary<int, int> Coefficients { get; } = new Dictionary<int, int>();
        public int B { get; set; } = 0;

        public void AddTerm(int varIndex, int coeff)
        {
            if (coeff == 0) return;

            if (Coefficients.TryGetValue(varIndex, out int existing))
            {
                int sum = existing + coeff;
                if (sum == 0)
                    Coefficients.Remove(varIndex);
                else
                    Coefficients[varIndex] = sum;
            }
            else
            {
                Coefficients[varIndex] = coeff;
            }
        }
    }
}
