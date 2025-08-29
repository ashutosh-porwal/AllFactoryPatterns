using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethodPattern.SurveyApplication.Product
{
    public interface ISurvey
    {
        string GetSurveyType();
        void CreateSurvey();
    }
}
