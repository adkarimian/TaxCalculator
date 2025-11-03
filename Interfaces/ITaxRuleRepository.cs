using System;
using System.Collections.Generic;
using System.Text;

namespace congestion.calculator.Interfaces
{
    public interface ITaxRuleRepository
    {
        public int GetTaxRuleAmountByTime(DateTime date);
    }
}
