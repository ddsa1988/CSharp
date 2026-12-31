using System;
using BatchProcess.Enums;
using BatchProcess.ViewModels;

namespace BatchProcess.Factories;

internal class PageFactory {
    private readonly Func<PageNames, PageViewModel> _pageFactory;

    public PageFactory(Func<PageNames, PageViewModel> pageFactory) {
        _pageFactory = pageFactory;
    }

    public PageViewModel GetPageViewModel(PageNames pageName) {
        return _pageFactory.Invoke(pageName);
    }
}