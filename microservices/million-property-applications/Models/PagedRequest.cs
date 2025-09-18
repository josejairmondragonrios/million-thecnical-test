namespace million_property_applications.Models;
public class PagedRequest {

    public int PageNumber { get; set; }

    public int PageSize {
        get => _pageSize;
        set => _pageSize = (value > 100) ? 100 : value;
    }

    private int _pageSize = 0;

    public string Filter { get; set; }

    public string Sort { get; set; }

    public PagedRequest () {
        PageNumber = 1;
        PageSize = 10;
        Filter = "";
        Sort = "";
    }
}