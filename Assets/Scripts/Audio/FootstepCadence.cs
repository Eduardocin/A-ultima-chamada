namespace UltimaChamada.Audio
{
    // UI03-SFX: one step per stride walked. Starting to walk steps at once; stopping resets;
    // frozen time (pause) neither steps nor resets.
    public sealed class FootstepCadence
    {
        private readonly float stride;
        private readonly float minSpeed;
        private float walked;

        public FootstepCadence(float stride, float minSpeed)
        {
            this.stride = stride > 0f ? stride : 0.01f;
            this.minSpeed = minSpeed;
            walked = this.stride;
        }

        public bool Advance(float speed, float deltaTime)
        {
            if (deltaTime <= 0f) return false;
            if (speed < minSpeed)
            {
                walked = stride;
                return false;
            }
            walked += speed * deltaTime;
            if (walked < stride) return false;
            walked %= stride;
            return true;
        }
    }
}
