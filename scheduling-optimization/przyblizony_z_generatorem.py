
import numpy as np
import random

# Parametry GA
POP_SIZE = 50
NUM_GENERATIONS = 200
MUTATION_RATE = 0.1
TOURNAMENT_SIZE = 3

def input_data():
    n = int(input("Podaj liczbę zadań: "))
    processing_times = np.zeros((n, 2))
    for i in range(n):
        t1 = int(input(f"Zadanie {i+1}, czas na maszynie 1: "))
        t2 = int(input(f"Zadanie {i+1}, czas na maszynie 2: "))
        processing_times[i][0] = t1
        processing_times[i][1] = t2

    m1_windows = eval(input("Podaj dostępność maszyny 1 jako listę przedziałów [(start, end), ...]: "))
    m2_windows = eval(input("Podaj dostępność maszyny 2 jako listę przedziałów [(start, end), ...]: "))

    return processing_times, m1_windows, m2_windows

def generate_instance(num_tasks=10, max_time=10, num_windows=3, max_window_time=50):
    processing_times = np.random.randint(1, max_time + 1, size=(num_tasks, 2))

    def generate_windows():
        windows = []
        last_end = 0
        for _ in range(num_windows):
            start = last_end + random.randint(0, 5)
            end = start + random.randint(5, max_window_time)
            windows.append((start, end))
            last_end = end
        return windows

    m1_windows = generate_windows()
    m2_windows = generate_windows()

    print("\n--- Wygenerowane dane ---")
    print("Czasy trwania zadań (Maszyna 1 | Maszyna 2):")
    for i in range(num_tasks):
        print(f"Zadanie {i + 1}: {processing_times[i][0]} | {processing_times[i][1]}")
    print("Okna dostępności maszyny 1:", m1_windows)
    print("Okna dostępności maszyny 2:", m2_windows)
    print("--- Koniec danych ---\n")

    return processing_times, m1_windows, m2_windows

def generate_individual(n):
    task_ids = list(range(n))
    order1 = task_ids.copy()
    order2 = task_ids.copy()
    random.shuffle(order1)
    random.shuffle(order2)
    return (order1, order2)

def evaluate(individual, processing_times, m1_windows, m2_windows):
    n = len(individual[0])
    start_times = np.zeros((n, 2))
    end_times = np.zeros((n, 2))

    m1_time = 0
    m2_time = 0

    def next_available(start_time, duration, windows):
        for (ws, we) in windows:
            if start_time <= we - duration:
                avail_start = max(start_time, ws)
                if avail_start + duration <= we:
                    return avail_start
        return float('inf')  # niedostępne

    for task in individual[0]:
        duration = processing_times[task][0]
        start = next_available(m1_time, duration, m1_windows)
        end = start + duration
        start_times[task][0] = start
        end_times[task][0] = end
        m1_time = end

    for task in individual[1]:
        duration = processing_times[task][1]
        start = next_available(m2_time, duration, m2_windows)
        start = max(start, end_times[task][0])
        end = start + duration
        start_times[task][1] = start
        end_times[task][1] = end
        m2_time = end

    Cmax = np.max(end_times)
    return Cmax,

def tournament_selection(population, fitnesses):
    selected = random.sample(list(zip(population, fitnesses)), TOURNAMENT_SIZE)
    selected.sort(key=lambda x: x[1])
    return selected[0][0]

def crossover(parent1, parent2):
    def order_crossover(p1, p2):
        size = len(p1)
        a, b = sorted(random.sample(range(size), 2))
        hole = p2[a:b]
        child = [item for item in p1 if item not in hole]
        return child[:a] + hole + child[a:]

    return (
        order_crossover(parent1[0], parent2[0]),
        order_crossover(parent1[1], parent2[1])
    )

def mutate(individual):
    def swap_mutation(seq):
        a, b = random.sample(range(len(seq)), 2)
        seq[a], seq[b] = seq[b], seq[a]
        return seq

    if random.random() < MUTATION_RATE:
        individual = (swap_mutation(individual[0]), individual[1])
    if random.random() < MUTATION_RATE:
        individual = (individual[0], swap_mutation(individual[1]))
    return individual

def genetic_algorithm(processing_times, m1_windows, m2_windows):
    n = processing_times.shape[0]
    population = [generate_individual(n) for _ in range(POP_SIZE)]

    for generation in range(NUM_GENERATIONS):
        fitnesses = [evaluate(ind, processing_times, m1_windows, m2_windows)[0] for ind in population]
        new_population = []
        for _ in range(POP_SIZE):
            parent1 = tournament_selection(population, fitnesses)
            parent2 = tournament_selection(population, fitnesses)
            child = crossover(parent1, parent2)
            child = mutate(child)
            new_population.append(child)
        population = new_population

    best_ind = min(population, key=lambda ind: evaluate(ind, processing_times, m1_windows, m2_windows))
    best_cmax = evaluate(best_ind, processing_times, m1_windows, m2_windows)[0]
    return best_ind, best_cmax

if __name__ == "__main__":
    mode = input("Wybierz tryb: (m)anualny czy (a)utomatyczny? ").lower()
    if mode == 'a':
        n = int(input("Liczba zadań: "))
        processing_times, m1_windows, m2_windows = generate_instance(num_tasks=n)
    else:
        processing_times, m1_windows, m2_windows = input_data()
        print("\n--- Wprowadzone dane ---")
        print("Czasy trwania zadań (Maszyna 1 | Maszyna 2):")
        for i in range(processing_times.shape[0]):
            print(f"Zadanie {i + 1}: {int(processing_times[i][0])} | {int(processing_times[i][1])}")
        print("Okna dostępności maszyny 1:", m1_windows)
        print("Okna dostępności maszyny 2:", m2_windows)
        print("--- Koniec danych ---\n")

    best_schedule, cmax = genetic_algorithm(processing_times, m1_windows, m2_windows)
    print("\nNajlepszy harmonogram (kolejność zadań):")
    print("Maszyna 1:", best_schedule[0])
    print("Maszyna 2:", best_schedule[1])
    print("Minimalne Cmax:", cmax)
