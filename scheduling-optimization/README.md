# Scheduling Optimization — Branch and Bound & Genetic Algorithm

A collection of Python implementations exploring exact and heuristic approaches to machine scheduling optimization.

The project was developed as part of the **Advanced Optimization Methods** coursework during the first semester of my Master's degree in Bioinformatics at **Poznań University of Technology (Politechnika Poznańska)**.

The implementations investigate scheduling problems involving multiple tasks, machine availability constraints, maintenance breaks, and the minimization of total schedule completion time (*makespan*).

## Project Background

Scheduling optimization is an important area of operations research and combinatorial optimization.

The objective is to determine an efficient order and timing of operations while respecting constraints such as machine availability, processing times, and task dependencies.

This project explores two approaches:

1. **Branch and Bound** — an exact search method that systematically explores candidate schedules and eliminates branches using lower bounds.
2. **Genetic Algorithm** — a population-based heuristic that searches for improved schedules through selection, crossover, and mutation.

The implementations address related but different two-machine scheduling models and are presented as separate experiments rather than a direct performance comparison.

## Implementations

### 1. Branch and Bound — Open Shop Scheduling

**File:** `jupiterdokladny.ipynb`

A Jupyter Notebook implementing a Branch and Bound algorithm for a two-machine Open Shop scheduling problem with periodic maintenance constraints.

In the Open Shop model, each task requires processing on both machines, but the order of its operations is not predetermined.

The implementation explores alternative operation sequences while ensuring that the same task cannot be processed simultaneously on both machines.

**Key features:**

- Random scheduling instance generation.
- Two-machine Open Shop scheduling.
- Branch and Bound search with priority queue management.
- Lower-bound estimation using machine workloads and remaining task processing times.
- Pruning of candidate solutions based on the best known completion time.
- Maintenance breaks controlled by a configurable working-time threshold.
- Calculation of execution time and number of explored nodes.
- Gantt chart visualization using Matplotlib.

The algorithm aims to minimize the maximum completion time, also known as **Cmax**.

### 2. Genetic Algorithm — Two-Machine Scheduling

**File:** `przyblizony_z_generatorem.py`

A Python implementation of a genetic algorithm for scheduling tasks on two machines with specified availability windows.

The model assumes that each task is processed first on Machine 1 and then on Machine 2.

Candidate schedules are represented by task sequences assigned to the two machines.

**Key features:**

- Automatic generation of scheduling instances.
- Manual input of processing times and machine availability windows.
- Population-based optimization.
- Tournament selection.
- Order-based crossover.
- Swap mutation.
- Fitness evaluation based on makespan (Cmax).
- Configurable population size, number of generations, mutation probability, and tournament size.
- Console output of the best schedule found.

The implementation uses a genetic algorithm to explore possible task sequences without exhaustively enumerating every permutation.

## Optimization Objective

Both implementations aim to minimize the makespan:

\[
C_{\max} = \max_j C_j
\]

where:

- \(C_j\) is the completion time of task \(j\).
- \(C_{\max}\) is the completion time of the entire schedule.

A smaller makespan indicates a shorter overall schedule.

The scheduling constraints differ between implementations, particularly regarding operation order, maintenance, and machine availability.

## Algorithms

### Branch and Bound

The Branch and Bound implementation maintains a search tree of partially constructed schedules.

For each node, the algorithm:

1. Identifies operations that have not yet been scheduled.
2. Calculates a lower bound based on remaining machine workloads and task processing requirements.
3. Generates new candidate schedules by selecting an unscheduled operation.
4. Accounts for machine availability and maintenance breaks.
5. Updates the best known complete schedule.
6. Eliminates branches whose lower bounds cannot improve the current best solution.

Candidate nodes are managed using a priority queue.

The resulting schedule is visualized using a Gantt chart showing individual operations and maintenance periods.

### Genetic Algorithm

The genetic algorithm operates on a population of candidate schedules.

Its main stages include:

1. **Population initialization** — generate random task sequences for both machines.
2. **Fitness evaluation** — calculate the makespan of each candidate.
3. **Tournament selection** — select parent schedules based on their fitness.
4. **Crossover** — combine parent sequences to generate new candidate solutions.
5. **Mutation** — modify task sequences by swapping selected positions.
6. **Population replacement** — create a new generation of candidate schedules.
7. **Termination** — stop after the configured number of generations.

The algorithm returns the best candidate from the final population.

Unlike Branch and Bound, this approach does not guarantee a globally optimal solution.

## Technologies

- Python 3
- NumPy
- Matplotlib
- Jupyter Notebook
- Genetic Algorithms
- Branch and Bound
- Combinatorial Optimization

The project primarily uses Python's standard libraries alongside NumPy and Matplotlib.

## Project Structure

```text
scheduling-optimization/
├── jupiterdokladny.ipynb
├── przyblizony_z_generatorem.py
└── README.md
```

## Running the Project

### Requirements

- Python 3
- Jupyter Notebook or JupyterLab
- NumPy
- Matplotlib

Install the required packages:

```bash
pip install numpy matplotlib notebook
```

### Branch and Bound

1. Open `jupiterdokladny.ipynb` in Jupyter Notebook or JupyterLab.
2. Review the scheduling parameters in the notebook.
3. Run the code cell.
4. Examine the generated instance, optimization results, and Gantt chart.

The example configuration uses:

- 6 tasks.
- Maximum operation duration of 3 time units.
- Maintenance threshold of 10 time units.
- Maintenance break duration of 2 time units.

These values can be modified in the notebook.

### Genetic Algorithm

Run the Python script:

```bash
python przyblizony_z_generatorem.py
```

Choose one of two input modes:

- **Automatic mode** — generate a scheduling instance with random processing times and machine availability windows.
- **Manual mode** — enter processing times and availability windows directly.

The program prints the selected task sequences and the resulting makespan.

The default genetic algorithm parameters are:

| Parameter | Value |
|---|---|
| Population size | 50 |
| Generations | 200 |
| Mutation rate | 0.1 |
| Tournament size | 3 |

These values can be modified directly in the script.

## Limitations

The implementations were developed for educational purposes and have not undergone comprehensive independent validation.

**Branch and Bound:**

- The search space can grow rapidly as the number of tasks increases.
- The implementation is designed specifically for a two-machine scheduling model.
- Maintenance handling is simplified and controlled by a fixed threshold and break duration.
- The reported optimality has not been independently verified for all possible instances.

**Genetic Algorithm:**

- The algorithm is stochastic, so results may vary between executions.
- It does not guarantee a globally optimal solution.
- Its performance depends on population size, mutation rate, generation count, and input characteristics.
- The machine availability and task-precedence handling are simplified and may require additional validation for some instances.
- Manual availability-window input uses Python's `eval()` function and should only be used with trusted input.

Although both programs minimize makespan, they solve different scheduling variants. Their results should not be directly compared without standardizing the problem constraints and test instances.

## Academic Context

**University:** Poznań University of Technology (Politechnika Poznańska)

**Field of Study:** Bioinformatics
