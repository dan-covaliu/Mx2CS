using MendixFunctionInterfaces;

namespace MendixFunction
{
    public class AddDaysMxFunction : IMxFunctionStrategy
    {
        public string Parse(string mendixFunction)
        {
            return "DateTime.Now.AddDays(3)";
        }
    }
}