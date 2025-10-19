namespace Restaurant.Web.Utility
{
    public class StaticDetail
    {
        public static string CouponApiBase { get; set; }
        public enum ApiType
        {
            GET=1,
            POST=2, 
            PUT=3,
            DELETE=4
        }
    }
}
