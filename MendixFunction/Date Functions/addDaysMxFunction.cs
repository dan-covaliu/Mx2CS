using MendixFunctionInterfaces;

namespace MendixFunction
{
    public class AddDaysMxFunction : IMxFunctionStrategy
    {
        private string initialDate;
        private string daysToAdd; 
        public string Parse(string mendixFunction)
        {
            string[] parts = mendixFunction.Split('(');
            string functionName = parts[0];
            string parameters = parts[1].TrimEnd(')');
            DetectFunctionComponents(parameters);
            return $"{initialDate}.AddDays({daysToAdd})";
        }

        private void DetectFunctionComponents(string parameters)
        {
            // detect if the parameters are in fact function calls on their own
            // ex: addDays(addDays(dateTime(2013,12,17,15,28,56)), find('thisismystring', 'i', 5))
            int firstPara = parameters.IndexOf('(');
            if (firstPara > 0)
            {
                // found an opening '('; looking for its closing pair,
                int matchingPara = parameters.IndexOf(')', firstPara + 1);
                int secondPara = parameters.IndexOf('(', firstPara + 1);
                if (secondPara > 0 && secondPara < matchingPara)
                {
                    //but stop if encountering a nested '('.
                    
                }
            }
            else
            {
                initialDate = parameters.Split(',')[0];
                daysToAdd = parameters.Split(',')[1];
            }
        }
    }
}