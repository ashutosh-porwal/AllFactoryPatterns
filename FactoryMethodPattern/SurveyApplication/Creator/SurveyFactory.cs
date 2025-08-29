using FactoryMethodPattern.SurveyApplication.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethodPattern.SurveyApplication.Creator
{
    public abstract class SurveyFactory
    {
        protected abstract ISurvey CreateSurveyObject();

        public ISurvey Create()
        {
            return CreateSurveyObject();
        }
    }
}
