namespace SurvivalMirror
{
    class Mirror
    {
        public int? Val;
        public MirrorMode Mode;

        public Mirror() 
        {
            Mode = MirrorMode.None;
        }

        public Mirror(int val, MirrorMode mode)
        {
            this.Val = val;
            this.Mode = mode;
        }

    }
}
