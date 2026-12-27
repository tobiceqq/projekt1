public static class Pravidla
{
    public static bool JeDostupny(Lekar lekar, int den, bool jeNocni)
    {
        if (lekar.NedostupneDny.Contains(den))
        {
            return false;
        }

        if (jeNocni && !lekar.MuzeNocni)
        {
            return false;
        }

        if (!jeNocni && !lekar.MuzeDenni)
        {
            return false;
        }

        return true;
    }
}