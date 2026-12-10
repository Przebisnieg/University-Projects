# University Projects

A collection of academic projects completed between **2021 and 2026** during my Bachelor's (Engineering) and Master's degree studies in **Bioinformatics at Poznań University of Technology (Politechnika Poznańska), Poland**.

This repository contains coursework, programming assignments, and larger academic projects developed throughout both degree programs.

## About the Repository

The projects cover different aspects of computer science and bioinformatics, combining theoretical knowledge with practical programming and problem-solving.

Depending on the course and project requirements, they explore topics such as:

- Algorithms and data structures
- Software development and object-oriented programming
- Data processing and analysis
- Computational methods and optimization
- Bioinformatics and biological data analysis
- Mathematical and statistical methods

The repository includes projects of varying complexity, from smaller programming assignments to more extensive applications and algorithmic implementations.

## Academic Background

**University:** Poznań University of Technology (Politechnika Poznańska)

**Field of Study:** Bioinformatics

**Study Period:** 2021–2026

**Degree Programs:**
- Bachelor of Engineering (BEng)
- Master of Science (MSc)

## Projects


| **Project** | **Description** | **Technologies** | **Degree** |
|---|---|---|---|
| [Partial Digest Problem Solver — Tabu Search](partial-digest-tabu-search/) | A desktop application solving the Partial Digest Problem using the Tabu Search metaheuristic. Includes instance generation, configurable optimization parameters, and results analysis. | C#, .NET 8, Windows Forms, Tabu Search | MSc | 
| [Scheduling Optimization — Branch and Bound & Genetic Algorithm](scheduling-optimization/) | Two Python implementations exploring exact and heuristic approaches to machine scheduling, including maintenance breaks and machine availability constraints. | Python, NumPy, Matplotlib, Jupyter Notebook | MSc | 
| [MedManager — Medical Database Application](medmanager-oracle-apex/) | An Oracle APEX application for managing healthcare facilities, doctors, appointments, medical examinations, and medical history. | Oracle APEX, SQL, PL/SQL | MSc |
| [RNA Structural Bioinformatics](rna-structural-bioinformatics/) | Five laboratory exercises exploring RNA secondary and tertiary structures, motif identification, structural annotations, and 3D structure comparison. | Python, Jupyter Notebook, NumPy, Biopython | MSc | 
| [Retinal Blood Vessel Segmentation — Medical Image Analysis](medical-image-analysis/) | Retinal fundus image segmentation using image preprocessing, feature extraction, Random Forest classification, and Convolutional Neural Networks. | Python, OpenCV, scikit-image, scikit-learn, TensorFlow, Keras | MSc |






### 1. Partial Digest Problem Solver — Tabu Search

An academic project developed during the first semester of my Master's degree in Bioinformatics as part of the Advanced Programming course.

The application addresses the Partial Digest Problem (PDP), a combinatorial reconstruction problem involving the identification of point positions from pairwise distance data.

It implements the Tabu Search metaheuristic to explore candidate solutions and find point configurations that reproduce the required distances.

**Key features:**
- Partial Digest Problem instance generation
- Support for noisy and manually defined instances
- Tabu Search optimization with configurable parameters
- Neighborhood exploration and tabu restrictions
- Restart and early-stopping mechanisms
- Asynchronous algorithm execution
- Solution quality analysis and execution statistics
- TXT report export
- Windows Forms graphical interface

**Technologies:** C#, .NET 8, Windows Forms, Tabu Search

**Academic context:** MSc in Bioinformatics — Advanced Programming

**[Source Code and Documentation](partial-digest-tabu-search/)**


### 2. Scheduling Optimization — Branch and Bound & Genetic Algorithm

An academic project developed during the first semester of my Master's degree in Bioinformatics as part of the Advanced Optimization Methods course.

The project explores two approaches to scheduling optimization: an exact Branch and Bound method for a two-machine Open Shop problem and a genetic algorithm for scheduling with machine availability windows.

Both implementations focus on minimizing the overall schedule completion time (makespan), while addressing different scheduling constraints.

**Key features:**
- Branch and Bound optimization with lower-bound pruning
- Genetic algorithm with tournament selection, crossover, and mutation
- Random instance generation
- Machine maintenance and availability constraints
- Configurable optimization parameters
- Makespan evaluation
- Gantt chart visualization
- Manual and automatic scheduling inputs

**Technologies:** Python, NumPy, Matplotlib, Jupyter Notebook

**Academic context:** MSc in Bioinformatics — Advanced Optimization Methods

**[Source Code and Documentation](scheduling-optimization/)**


### 3. MedManager — Medical Database Application

An academic database application developed in 2025 during my Master's degree in Bioinformatics at Poznań University of Technology.

MedManager is a prototype healthcare information management system created with Oracle APEX, SQL, and PL/SQL.

The application provides database-driven interfaces for managing healthcare facilities, doctors, appointments, medical examinations, and medical history.

**Key features:**
- Healthcare facility and doctor management
- Medical appointment management
- Medical examination records
- Medical history and appointment details
- User management
- SQL-based reports and data entry forms
- PL/SQL database processing
- Oracle APEX authentication

**Technologies:** Oracle APEX, SQL, PL/SQL, Oracle Database

**Academic context:** MSc in Bioinformatics — Database Systems

**[Source Code and Documentation](medmanager-oracle-apex/)**


### 4. RNA Structural Bioinformatics

A collection of five laboratory exercises completed during my Master's degree in Bioinformatics at Poznań University of Technology.

The project explores computational methods for analyzing RNA secondary and tertiary structures, including structural representations, motif detection, and comparison of three-dimensional RNA models.

**Key topics:**
- RNA dot-bracket and BPSEQ representations
- Secondary-structure motif identification
- RNA sequence alignment and structural analysis
- GNRA and UNCG motif detection using DSSR data
- PDB structure parsing and base-pair analysis
- RNA 3D structure comparison using RMSD and MCQ
- Processing biological sequence and structural data

**Technologies:** Python, Jupyter Notebook, NumPy, Biopython

**Academic context:** MSc in Bioinformatics — Structural Bioinformatics of RNA

**[Source Code and Documentation](rna-structural-bioinformatics/)**



### 5. Retinal Blood Vessel Segmentation — Medical Image Analysis

An academic project developed during my Master's degree in Bioinformatics at Poznań University of Technology as part of the Medical Informatics course.

The project focuses on the automatic segmentation of retinal blood vessels in fundus photographs using traditional image processing, machine learning, and deep learning techniques.

It explores different approaches to image preprocessing, feature extraction, and pixel-level classification, comparing segmentation results with reference vessel annotations.

**Key features:**
- Retinal fundus image preprocessing and RGB channel analysis
- Contrast enhancement using CLAHE and Frangi filtering
- Threshold-based blood vessel segmentation
- Image feature extraction and analysis
- Random Forest classification
- Convolutional Neural Network (CNN) implementation
- Segmentation evaluation using reference masks
- Visualization of predictions and segmentation errors

**Technologies:** Python, OpenCV, NumPy, scikit-image, scikit-learn, TensorFlow, Keras, Jupyter Notebook

**Academic context:** MSc in Bioinformatics — Medical Informatics

**[Source Code and Documentation](medical-image-analysis/)**


## Repository Organization

Projects are preserved primarily as examples of academic coursework and programming experience.

Some implementations reflect the tools, knowledge, and course requirements available at the time of their development. They are not necessarily intended as production-ready software.

Where appropriate, documentation may be expanded to make older projects easier to understand and run without changing their original functionality.

## Notes

These projects were developed for educational purposes during my studies at Poznań University of Technology.
