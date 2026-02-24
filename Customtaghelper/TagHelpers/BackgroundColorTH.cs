using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Customtaghelper.TagHelpers
{
//target element used in view page
    [HtmlTargetElement(Attributes = "background-color")]

    public class BackgroundColorTH : TagHelper
    {
        
        public string BackgroundColor { get; set; }


        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            //output.TagName="
            //output.TagMode = TagMode.StartTagAndEndTag;
            output.Attributes.SetAttribute("class", $"btn btn-{BackgroundColor}");
        }
    }
}
