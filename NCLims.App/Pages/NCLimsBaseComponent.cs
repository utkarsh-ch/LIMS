using System;
using System.Threading;
using System.Threading.Tasks;
using Blazored.Toast.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using NCLims.Business;
using NCLims.Data;
using Telerik.Blazor.Components.Common;
using Log = Serilog.Log;

namespace NCLims.App.Pages;

public class NClimsBaseComponent : BaseComponent
{
    [Inject] public NCLimsContextFactory CtxFactory { get; set; }
    [Inject] public SelectorService SelectorService { get; set; }
    [Inject] public IToastService ToastService { get; set; }
    [Inject] public IUserDetailService UserService { get; set; }
    [Inject] public IJSRuntime JSRuntime { get; set; }

    private readonly int? _labId = null;
    private readonly int? _stateId = null;
    private bool? _isInitialDataLoadComplete;
    private bool _isWindowLoaderVisible;

    protected CancellationTokenSource TokenSource { get; set; } = new(); // for debouncing
    protected int LabId => _labId ?? GetLabId();
    protected int StateId => _stateId ?? GetStateId();
    protected string LabToken => GetLabToken();
    [CascadingParameter] public Action<bool> ShowLoaderAction { get; set; }
    public bool IsWindowLoaderVisible
    {
        get => _isWindowLoaderVisible;
        set
        {
            if (value == _isWindowLoaderVisible) return;
            _isWindowLoaderVisible = value;
            ShowLoaderAction?.Invoke(DisplayLoader());
        }
    }
    [Parameter]
    public bool? IsInitialDataLoadComplete
    {
        get => _isInitialDataLoadComplete;
        set
        {
            if (value == _isInitialDataLoadComplete) return;
            _isInitialDataLoadComplete = value;
            ShowLoaderAction?.Invoke(DisplayLoader());
        }
    }
    public bool IsPageLoaded { get; set; }
    public bool Loading { get; set; }

    public bool DisplayLoader()
    {
        var isDataIncomplete = !(bool)(IsInitialDataLoadComplete ?? true);
        var returnValue = IsWindowLoaderVisible || isDataIncomplete;

        return returnValue;
    }

    protected override async Task OnInitializedAsync()
    {
        try
        {
            TurnWindowLoaderOn();
            await base.OnInitializedAsync();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "");
            throw;
        }
        finally
        {
            TurnWindowLoaderOff();
        }
    }

    protected int GetLabId()
    {
        var ret = UserService.Lab.Id;
        return ret;
    }

    protected string GetLabToken()
    {
        var ret = UserService.Lab.LabToken;
        return ret.ToString();
    }

    protected string GetStateAbbreviation()
    {
        var ret = UserService.USState.Abbreviation;
        return ret;
    }

    protected int GetStateId()
    {
        var ret = UserService.USState.Id;
        return ret;
    }

    protected bool IsOhio()
    {
        var ret = UserService.USState.Abbreviation == "OH";
        return ret;
    }

    protected bool IsMich()
    {
        var ret = UserService.USState.Abbreviation == "MI";
        return ret;
    }

    public void TurnInitialDataLoaderOff()
    {
        IsInitialDataLoadComplete = true;
    }

    public void TurnInitialDataLoaderOn()
    {
        if (!IsPageLoaded)
            IsInitialDataLoadComplete = false;
    }

    public void TurnWindowLoaderOff()
    {
        IsWindowLoaderVisible = false;
    }

    public void TurnWindowLoaderOn()
    {
        IsWindowLoaderVisible = true;
    }
}