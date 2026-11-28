using AutoHubApp.BLL_LINQ;
using AutoHubApp.BLL_SP;
using AutoHubApp.Interfaces;

namespace AutoHubApp.Factory
{
    public enum BLLType
    {
        LINQ,
        StoredProcedure
    }

    public static class BusinessLogicFactory
    {
        public static IBusinessLogic CreateBusinessLogic(BLLType type)
        {
            switch (type)
            {
                case BLLType.LINQ:
                    return new LINQBusinessLogic();
                case BLLType.StoredProcedure:
                    return new SPBusinessLogic();
                default:
                    return new LINQBusinessLogic(); // Default to LINQ
            }
        }
    }
}


