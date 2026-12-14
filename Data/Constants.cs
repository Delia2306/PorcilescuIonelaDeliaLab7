namespace PorcilescuIonelaDeliaLab7.Data;

public static class Constants
{
    public static string BaseAddress =
        DeviceInfo.Platform == DevicePlatform.Android
            ? "http://10.0.2.2:5173/"
            : "http://localhost:5173/";
}