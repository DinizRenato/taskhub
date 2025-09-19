using MyCompany.Taskhub.Debugging;

namespace MyCompany.Taskhub;

public class TaskhubConsts
{
    public const string LocalizationSourceName = "Taskhub";

    public const string ConnectionStringName = "Default";

    public const bool MultiTenancyEnabled = true;


    /// <summary>
    /// Default pass phrase for SimpleStringCipher decrypt/encrypt operations
    /// </summary>
    public static readonly string DefaultPassPhrase =
        DebugHelper.IsDebug ? "gsKxGZ012HLL3MI5" : "c1fe1c3ea6514e739f8aa684d560ca04";
}
