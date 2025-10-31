using System.Web.Optimization;

namespace GEDMA
{
    public class BundleConfig
    {
        // Para obtener más información sobre las uniones, visite https://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            var dxBundle = new ScriptBundle("~/bundles/js").Include(
                          "~/Content/JS/Jquery/jquery-3.5.1.js",
                          "~/Content/JS/Jquery/jquery.validate.js",

                          "~/Content/JS/Dx/cldr.min.js",
                          "~/Content/JS/Dx/cldr/event.js",
                          "~/Content/JS/Dx/cldr/supplemental.js",
                          "~/Content/JS/Dx/cldr/unresolved.js",

                          "~/Content/JS/Dx/globalize.min.js",
                          "~/Content/JS/Dx/globalize/message.js",
                          "~/Content/JS/Dx/globalize/number.js",
                          "~/Content/JS/Dx/globalize/currency.js",
                          "~/Content/JS/Dx/globalize/date.js",

                         "~/Content/JS/Dx/jspdf.plugin.autotable.min.js",
                         "~/Content/JS/Dx/jspdf.umd.min.js",
                         "~/Content/JS/Dx/jszip.min.js",
                         "~/Content/JS/Dx/dx.all.js",
                         "~/Content/JS/Dx/localization/dx.messages.es.js",

                         "~/Content/JS/Moment/moment-with-locales.js",
                         "~/Content/JS/Jquery/localization/messages_es.js",
                         "~/Content/JS/Bootstrap/bootstrap.bundle.min.js",
                         "~/Content/JS/Bootstrap/tempusdominus-bootstrap-4.min.js",
                         "~/Content/JS/xlsx/xlsx.full.min.js");

            dxBundle.Transforms.Clear();
            bundles.Add(dxBundle);

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                          "~/Content/JS/Ajax/ajax-call.js",
                          "~/Content/JS/Daterangepicker/daterangepicker.min.js",
                          "~/Content/JS/Select2/select2.min.js",
                          "~/Content/JS/Select2/es.min.js",
                          "~/Content/JS/SweetAlert2/sweetalert2.js",
                          "~/Content/JS/Js-Vistas/Funciones_Globales.js"));

            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new Bundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.js"));

            bundles.Add(new StyleBundle("~/Content/css").Include(
                      "~/Content/bootstrap.css",
                      "~/Content/Css/Select2/select2.min.css",
                      "~/Content/Css/SweetAlert2/sweetalert2.css",
                      "~/Content/Site.css",
                      "~/Content/Css/Daterangepicker/daterangepicker.css"));
        }
    }
}