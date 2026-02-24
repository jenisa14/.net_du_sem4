using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Customtaghelper.TagHelpers
{
    //[]
    public class TagHelperDemo : Microsoft.AspNetCore.Razor.TagHelpers.TagHelper

    {
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            base.Process(context, output);
        }
    }
}
