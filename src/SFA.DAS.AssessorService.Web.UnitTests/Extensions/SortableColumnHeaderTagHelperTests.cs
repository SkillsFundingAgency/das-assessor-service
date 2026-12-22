using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.AspNetCore.Routing;
using Moq;
using NUnit.Framework;
using SFA.DAS.AssessorService.Web.Extensions.TagHelpers;
using System.Collections.Generic;
using System.IO;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace SFA.DAS.AssessorService.Web.UnitTests.Extensions
{
    [TestFixture]
    public class SortableColumnHeaderTagHelperTests
    {
        [TestCase(true, "Asc", "Desc", "Desc")]
        [TestCase(true, "Desc", "Asc", "Asc")]
        [TestCase(false, "Asc", "Asc", "Asc")]
        [TestCase(false, "Desc", "Desc", "Desc")]
        [TestCase(false, "<test>", "<test>", "&lt;test&gt;")]
        [TestCase(false, "\"test\"", "\"test\"", "&quot;test&quot;")]
        public async Task ProcessAsync_RendersSortDirectionSafely(
            bool matchingColumn,
            string sortDirection,
            string expectedDirection,
            string expectedEncodedDirection)
        {
            var generator = new Mock<IHtmlGenerator>();
            RouteValueDictionary generatedRouteValues = null;

            generator.Setup(x => x.GenerateActionLink(
                    It.IsAny<ViewContext>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<object>(),
                    It.IsAny<object>()))
                .Returns(new InvocationFunc(invocation =>
                {
                    var linkText = (string)invocation.Arguments[1];

                    generatedRouteValues =
                        new RouteValueDictionary(invocation.Arguments[7]);

                    var htmlAttributes =
                        (IDictionary<string, object>)invocation.Arguments[8];

                    var link = new TagBuilder("a");
                    link.MergeAttributes(htmlAttributes);
                    link.InnerHtml.Append(linkText);

                    return link;
                }));

            var tagHelper = new SfaSortableColumnHeaderTagHelper(generator.Object)
            {
                ViewContext = new ViewContext(),
                SfaSortColumn = "Name",
                SfaTableSortColumn = matchingColumn ? "Name" : "Date",
                SfaSortDirection = sortDirection
            };

            var context = new TagHelperContext(
                new TagHelperAttributeList(),
                new Dictionary<object, object>(),
                "test");

            var output = new TagHelperOutput(
                "sfa-sortable-column-header",
                new TagHelperAttributeList(),
                (_, _) => Task.FromResult<TagHelperContent>(
                    new DefaultTagHelperContent()
                        .SetHtmlContent("<strong>A &amp; B</strong>")));

            await tagHelper.ProcessAsync(context, output);

            using var writer = new StringWriter();
            output.WriteTo(writer, HtmlEncoder.Default);

            var html = writer.ToString();

            Assert.Multiple(() =>
            {
                Assert.That(
                    output.Attributes["data-SortDirection"].Value,
                    Is.EqualTo(expectedDirection));

                Assert.That(html,
                    Does.Contain($"data-SortDirection=\"{expectedEncodedDirection}\""));

                Assert.That(html,
                    Does.Contain("<strong>A &amp; B</strong>"));

                Assert.That(generatedRouteValues["SortDirection"],
                    Is.EqualTo(expectedDirection));

                Assert.That(generatedRouteValues["SortColumn"],
                    Is.EqualTo("Name"));
            });
        }
    }
}