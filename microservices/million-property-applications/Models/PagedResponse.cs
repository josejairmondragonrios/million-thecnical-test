namespace million_property_applications.Models;

public class PagedResponse<T> {

    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalRecords { get; set; }
    public T Data { get; private set; } = default!;
    public bool Succeeded { get; set; }
    public string[] Errors { get; private set; } = default!;
    public string Message { get; private set; } = default!;

    public PagedResponse () { }

    public PagedResponse (T data, int pageNumber, int pageSize) {
        this.PageNumber = pageNumber;
        this.PageSize = pageSize;
        this.Succeeded = true;
        this.Message = string.Empty;
        this.Errors = [];
        this.Data = data;
    }
}