namespace Final_Exam.Utilities
{
    public static class FileUploadExtension
    {
        public static string SaveImage(this IFormFile imagefile, IWebHostEnvironment _env, string folder)
        {
            string path = Path.Combine(_env.WebRootPath,folder);
            string fileName = Guid.NewGuid().ToString() + "_" + imagefile.FileName;
            string fullpath = Path.Combine(path, fileName);

            if(!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            using (var stream = new FileStream(fullpath, FileMode.Create))
            {
                imagefile.CopyTo(stream);
            }
            return fileName;
        }
    }
}
