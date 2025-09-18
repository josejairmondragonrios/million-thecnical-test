namespace million_property_applications.Models;
public class Response<T> {

    public T Data { get; private set; } = default!;
    public bool Succeeded { get; set; }
    public string[] Errors { get; set; } = default!;
    public string Message { get; set; } = default!;

    public Response () { }

    public Response (T data) {
        this.Succeeded = true;
        this.Message = string.Empty;
        this.Errors = [];
        this.Data = data;
    }
}
