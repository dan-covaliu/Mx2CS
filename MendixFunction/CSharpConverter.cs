using MendixFunctionInterfaces;

namespace MendixFunction
{
    public class CSharpConverter : ICSharpConverter
    {
        public string Convert(string mendixFunction)
        {
            return ParseMendixFunction(mendixFunction);
        }

        private string ParseMendixFunction(string mendixFunction)
        {
            string result = null;
            MxFunctionContext context = new MxFunctionContext(new MxIdentityFunction());
            string functionName = mendixFunction.Split('(')[0];
            if (functionName.Length > 0)
            {
                switch (functionName)
                {
                    case "addDays":
                        context.SetStrategy(new AddDaysMxFunction());
                        break;
                    default:
                        result = string.Empty;
                        break;
                }
            }
            return context.ExecuteStrategy(mendixFunction);
        }
    }
}