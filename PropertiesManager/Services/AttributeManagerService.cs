using NXOpen;
using PropertiesManager.Constants;

namespace PropertiesManager.Services
{
    /// <summary>
    /// Reads title-block user attributes off a specific part. Takes the target <see cref="Part"/>
    /// explicitly. For PropertiesManager the relevant part is the work part itself (the tool writes
    /// TITLEBLOCK attributes directly onto it), not a parent assembly.
    /// </summary>
    public static class AttributeManagerService
    {
        public static string GetAttribute(Part part, string category, string title)
        {
            AttributeIterator itr = part.CreateAttributeIterator();
            itr.SetIncludeOnlyCategory(category);
            itr.SetIncludeOnlyTitle(title);

            foreach (var att in part.GetUserAttributes(itr))
            {
                if (att.Title == title)
                    return att.StringValue;
            }

            return null;
        }

        public static string GetDesignBy(Part part) =>
            GetAttribute(part, AttributeNames.CATEGORY_TITLEBLOCK, AttributeNames.TITLE_DESIGNBY);

        public static string GetModelName(Part part) =>
            GetAttribute(part, AttributeNames.CATEGORY_TITLEBLOCK, AttributeNames.TITLE_MODEL_NAME);

        public static string GetPartName(Part part) =>
            GetAttribute(part, AttributeNames.CATEGORY_TITLEBLOCK, AttributeNames.TITLE_PART);
    }
}
