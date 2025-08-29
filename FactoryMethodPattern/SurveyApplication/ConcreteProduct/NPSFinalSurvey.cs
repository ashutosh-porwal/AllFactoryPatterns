using FactoryMethodPattern.SurveyApplication.Product;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethodPattern.SurveyApplication.ConcreteProduct
{
    public class NPSFinalSurvey : ISurvey
    {
        public void CreateSurvey()
        {
            Console.WriteLine("NPS Final Survey Created");
        }

        public string GetSurveyType()
        {
            return "NPS Final";
        }
    }
}
