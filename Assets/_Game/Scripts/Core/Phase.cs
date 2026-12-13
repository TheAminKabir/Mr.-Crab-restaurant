namespace KrustyRush
{
    // Earlier standalone demos share the current scene and stop at their milestone.
    public static class Phase
    {
#if M4_DEMO
        public static int Number => 4;
#elif M5_DEMO
        public static int Number => 5;
#else
        public static int Number => 6;
#endif
        public static bool Recipes => Number>=5;
        public static bool Cooking => Number>=6;
    }
}
