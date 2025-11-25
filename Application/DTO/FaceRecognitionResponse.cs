namespace Application.DTO
{
    public class FaceRecognitionResponse
    {
        public string Code { get; set; } = string.Empty;
        public string? Name { get; set; }
        public double? Confidence { get; set; }
        public string? Confidence_level { get; set; }
        public string? Confidence_label { get; set; }
        public bool Recognized { get; set; }
        public string? Message { get; set; }
        public List<int>? Bbox { get; set; }
    }
}
