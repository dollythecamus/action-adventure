namespace ActionAdventure.Player
{
    /// <summary>
    /// One verb. A state reads the snapshot and the context, writes velocities, publishes a pose and a
    /// camera policy, and asks the motor for a transition — it never knows another state exists.
    /// </summary>
    public interface IMotorState
    {
        MotorStateId Id { get; }

        void Enter(MotorContext context);

        void Tick(MotorContext context, MotorInput input, float dt);

        void Exit(MotorContext context);
    }
}
