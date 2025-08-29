using FactoryMethodPattern.SurveyApplication.ConcreteProduct;
using FactoryMethodPattern.SurveyApplication.Creator;
using FactoryMethodPattern.SurveyApplication.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethodPattern.SurveyApplication.ConcreteCreator
{
    public class NPSFinalSurveyFactory : SurveyFactory
    {
        protected override ISurvey CreateSurveyObject()
        {
            return new NPSFinalSurvey();
        }
    }
}
