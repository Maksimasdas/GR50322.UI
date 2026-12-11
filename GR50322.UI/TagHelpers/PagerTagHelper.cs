using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using System.Text.Encodings.Web;

namespace GR50322.UI.TagHelpers
{
    [HtmlTargetElement("pager", TagStructure = TagStructure.WithoutEndTag)]
    public class PagerTagHelper : TagHelper
    {
        [ViewContext]
        [HtmlAttributeNotBound]
        public ViewContext ViewContext { get; set; } = default!;

        public int PageCurrent { get; set; }
        public int PageTotal { get; set; }
        public string Action { get; set; } = "Index";
        public string Controller { get; set; } = "Product";
        public string? Category { get; set; }

        private int Prev => PageCurrent == 1 ? 1 : PageCurrent - 1;
        private int Next => PageCurrent == PageTotal ? PageTotal : PageCurrent + 1;

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            // Если страница всего одна, ничего не выводим
            if (PageTotal <= 1)
            {
                output.SuppressOutput();
                return;
            }

            output.TagName = "div";
            output.Attributes.Add("class", "row");

            var nav = new TagBuilder("nav");
            nav.Attributes.Add("aria-label", "Page navigation");

            var ul = new TagBuilder("ul");
            ul.AddCssClass("pagination");
            ul.AddCssClass("justify-content-center");
            ul.AddCssClass("mt-4");

            // 1. Кнопка "Назад"
            ul.InnerHtml.AppendHtml(CreateListItem(Prev, "<span aria-hidden=\"true\">&laquo;</span>", Prev == PageCurrent));

            // 2. Номера страниц
            for (int i = 1; i <= PageTotal; i++)
            {
                ul.InnerHtml.AppendHtml(CreateListItem(i, i.ToString(), i == PageCurrent));
            }

            // 3. Кнопка "Вперед"
            ul.InnerHtml.AppendHtml(CreateListItem(Next, "<span aria-hidden=\"true\">&raquo;</span>", Next == PageCurrent));

            nav.InnerHtml.AppendHtml(ul);
            output.Content.AppendHtml(nav);
        }

        private TagBuilder CreateListItem(int pageNo, string innerText, bool isDisabledOrActive)
        {
            var li = new TagBuilder("li");
            li.AddCssClass("page-item");

            if (isDisabledOrActive && (innerText.Contains("laquo") || innerText.Contains("raquo")))
                li.AddCssClass("disabled");
            else if (isDisabledOrActive)
                li.AddCssClass("active");

            var a = new TagBuilder("a");
            a.AddCssClass("page-link");

            // Используем IUrlHelper из ViewContext
            var urlHelperFactory = ViewContext.HttpContext.RequestServices.GetRequiredService<IUrlHelperFactory>();
            var urlHelper = urlHelperFactory.GetUrlHelper(ViewContext);

            var url = urlHelper.Action(Action, Controller, new { pageNo = pageNo, category = Category });

            a.Attributes.Add("href", url);
            a.InnerHtml.AppendHtml(innerText);

            li.InnerHtml.AppendHtml(a);
            return li;
        }
    }
}