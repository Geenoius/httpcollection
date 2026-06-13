namespace HttpCollection.Model.Config
{
    public class CorsConfig
    {
        public bool EnableCors { get; set; }
        public string[] AllowedOrigins { get; set; }
        public string[] AllowedMethods { get; set; }
        public string[] AllowedHeaders { get; set; }
        public bool AllowCredentials { get; set; }
        public string[] StaticFileCorsPaths { get; set; }
    }
}
