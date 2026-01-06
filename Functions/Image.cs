namespace FCILibararyManagementSystemReactApp.Server.Functions
{
    public static class Image
    {
        public static byte[] ConvertImageToByteArray(IFormFile imageIn)
        {

            if (imageIn == null || imageIn.Length == 0)
                return null;

            using (MemoryStream ms = new MemoryStream())
            {
                imageIn.CopyTo(ms);
                return ms.ToArray();
            }

        }

    }
}
