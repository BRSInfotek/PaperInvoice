using System.Web.Mvc;
using System.Web.Optimization;



//NOTE:--    Please replace BRS07 with prefix of your module..



namespace BRS07 //  Please replace namespace with prefix of your module..
{
    public class BRS07AreaRegistration : AreaRegistration
    {
        public override string AreaName
        {
            get
            {
                return "BRS07";   //Please replace "BRS07" with prefix of your module.......
            }
        }

        public override void RegisterArea(AreaRegistrationContext context)
        {
            context.MapRoute(
                "BRS07_default",
                "BRS07/{controller}/{action}/{id}",
                new { action = "Index", id = UrlParameter.Optional }
                , new[] { "BRS07.Controllers" }
            );    // Please replace BRS07 with prefix of your module...


            StyleBundle style = new StyleBundle("~/Areas/BRS07/Contents/BRS07Style");
            ScriptBundle script = new ScriptBundle("~/Areas/BRS07/Scripts/BRS07Js");

            //style.Include("~/Areas/BRS07/Contents/BRS07.all.min.css");
            //script.Include("~/Areas/BRS07/Scripts/dist/BRS07.all.min.js");
            //script.Include("~/Areas/BRS07/Scripts/dist/React.min.js");
            //script.Transforms.Clear();
            //script.Transforms.Add(new NoTransform());

            //script.Include("~/Areas/BRS07/Scripts/model/BRS07_calloutInventory.js");
            style.Include("~/Areas/BRS07/Contents/BRS07.all.min.css");
            script.Include("~/Areas/BRS07/Scripts/BRS07.all.min.js");

            VAdvantage.ModuleBundles.RegisterScriptBundle(script, "BRS07", 10);
            VAdvantage.ModuleBundles.RegisterStyleBundle(style, "BRS07", 10);
        }
    }

    //public sealed class NoTransform : IBundleTransform
    //{
    //    public void Process(BundleContext context, BundleResponse response)
    //    {
    //        // Do nothing: keep content as-is (no minify, no parse)
    //    }
    //}
}