using Entities.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Services.Contracts;

namespace StoreApp.Infrastructure.TagHelpers
{
    [HtmlTargetElement("div", Attributes = "Products")]
    public class LatestProductTagHelper : TagHelper
    {
        private readonly IServiceManager _manager;
        [HtmlAttributeName("number")]
        public int Number { get; set; }

        public LatestProductTagHelper(IServiceManager manager)
        {
            _manager = manager;
        }
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var products = _manager.ProductService.GetLatestProducts(Number, false);

            var div = new TagBuilder("div");
            div.AddCssClass("bg-primary text-white p-3 rounded shadow-sm");

            var h6 = new TagBuilder("h6");
            h6.AddCssClass("fw-bold mb-3");
            h6.InnerHtml.AppendHtml("<i class='fa fa-box text-black me-2'></i>Latest Products");

            var ul = new TagBuilder("ul");
            ul.AddCssClass("list-unstyled mb-0");

            foreach (Product product in products)
            {
                var li = new TagBuilder("li");
                li.AddCssClass("mb-2");

                var a = new TagBuilder("a");
                a.Attributes.Add("href", $"/product/get/{product.ProductId}");
                a.AddCssClass("text-decoration-none text-light small d-block");
                a.InnerHtml.Append(product.ProductName ?? "Unnamed Product");

                li.InnerHtml.AppendHtml(a);
                ul.InnerHtml.AppendHtml(li);
            }

            div.InnerHtml.AppendHtml(h6);
            div.InnerHtml.AppendHtml(ul);
            output.Content.SetHtmlContent(div);
        }
    }
}