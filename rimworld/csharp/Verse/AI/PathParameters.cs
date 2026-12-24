namespace Verse.AI;

public static class PathParameters
{
	public static PathingParameters smart;

	public static PathingParameters animal;

	public static PathingParameters robot;

	public static PathingParameters stupid;

	static PathParameters()
	{
		smart = new PathingParameters();
		smart.cost_lockedHostileDoor = 250;
		animal = new PathingParameters();
		animal.cost_lockedHostileDoor = 100;
		robot = new PathingParameters();
		robot.cost_lockedHostileDoor = 50;
		stupid = new PathingParameters();
		stupid.cost_lockedHostileDoor = 50;
	}
}
