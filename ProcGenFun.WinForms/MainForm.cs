namespace ProcGenFun.WinForms;

using ProcGenFun.Distributions;
using RandN;
using RandN.Distributions;
using RandN.Extensions;

public partial class MainForm : Form
{
    private readonly IRng rng;

    public MainForm(IRng rng)
    {
        this.rng = rng;

        InitializeComponent();
    }

    private void VisualiseDistributionsButton_Click(object sender, EventArgs e)
    {
        new DistributionsForm(this.rng).Show();
    }

    private void MazesButton_Click(object sender, EventArgs e)
    {
        new MazeForm(this.rng).Show();
    }

    private void BirthdaysButton_Click(object sender, EventArgs e)
    {
        new BirthdaysForm(this.rng).Show();
    }

    private void DiceButton_Click(object sender, EventArgs e)
    {
        new DiceForm(this.rng).Show();
    }

    private void RandomWalkButton_Click(object sender, EventArgs e)
    {
        new RandomWalkForm(this.rng).Show();
    }

    private void FlagsButton_Click(object sender, EventArgs e)
    {
        new FlagsForm(this.rng).Show();
    }

    private void AgesButton_Click(object sender, EventArgs e)
    {
        const int youngest = 18;
        const int oldest = 67;
        const int population = 600;

        var ageDist = Uniform.NewInclusive(youngest, oldest);

        var agesDist = ageDist.Repeat(population).Select(x => x.ToList());

        var missingAgeProbabilityDist =
            agesDist.EstimateProbability(ages => HasMissingAge(ages, youngest, oldest), sampleCount: 100_000);

        var missingAgeProbability = missingAgeProbabilityDist.Sample(this.rng);
        var missingAgePercentage = missingAgeProbability * 100;

        MessageBox.Show(
            $"Probability of there being an age that no-one is: {missingAgePercentage:N3}%");
    }

    private static bool HasMissingAge(IReadOnlyList<int> ages, int youngest, int oldest)
    {
        for (var age = youngest; age <= oldest; age++)
        {
            if (!ages.Contains(age))
            {
                return true;
            }
        }

        return false;
    }
}
