# Retinal Blood Vessel Segmentation — Medical Image Analysis

A Python-based medical image analysis project focused on the **segmentation of retinal blood vessels in fundus photographs** using traditional image processing techniques, machine learning, and deep learning.

The project was developed as part of the **Medical Informatics** coursework during my Bioinformatics studies at **Poznań University of Technology (Politechnika Poznańska), Poland**.

It explores different approaches to identifying blood vessels in retinal images, ranging from basic thresholding and image enhancement to Random Forest classification and Convolutional Neural Networks (CNNs).

## Project Background

Retinal blood vessel segmentation is an important task in medical image analysis. Identifying vascular structures in fundus photographs can support the quantitative analysis of retinal images and research into ophthalmological conditions.

However, automatic segmentation is challenging because retinal blood vessels vary in width, contrast, orientation, and visibility. Thin vessels can be difficult to distinguish from the background, while image artifacts and uneven illumination may reduce segmentation accuracy.

This project investigates how different image processing and classification methods perform on retinal fundus photographs.

The experiments use images and reference vessel annotations from the **High-Resolution Fundus (HRF) dataset**.

## Project Objectives

The main objectives were to:

- Explore different image preprocessing techniques.
- Improve the visibility of retinal blood vessels.
- Investigate the usefulness of individual RGB channels.
- Implement a simple threshold-based segmentation method.
- Extract image features for machine learning.
- Train and evaluate a Random Forest classifier.
- Develop a Convolutional Neural Network for pixel-level segmentation.
- Compare predicted vessel masks against manually annotated reference images.
- Analyze segmentation errors and limitations.

## Methods and Implementation

### 1. Image Preprocessing

The first stage focuses on preparing retinal photographs for further analysis.

**RGB Channel Analysis**

The input images are separated into their red, green, and blue channels to investigate differences in vessel visibility.

The experiments indicate that the green channel generally provides the most useful contrast for identifying blood vessels.

**Grayscale Conversion**

Images are converted to grayscale to simplify subsequent processing and reduce the complexity of intensity-based operations.

**CLAHE — Contrast Limited Adaptive Histogram Equalization**

CLAHE is applied to improve local image contrast, particularly in areas containing thin or low-contrast vessels.

Although contrast enhancement can make blood vessels more visible, it can also amplify background noise and image artifacts.

**Frangi Vesselness Filter**

The Frangi filter is used to enhance elongated, vessel-like structures.

The project investigates the filter both independently and in combination with CLAHE to examine how preprocessing affects vessel visibility.

### 2. Threshold-Based Segmentation

A basic segmentation approach uses a fixed intensity threshold applied to the green channel.

Pixels are classified according to their intensity, producing a binary vessel mask.

This method serves as a simple baseline for comparison with more advanced approaches.

The experiments demonstrate its limitations, particularly its sensitivity to varying image contrast, lighting conditions, and vessel thickness.

### 3. Image Feature Extraction

The project explores several image characteristics that can be useful for classification.

These include:

- RGB and HSV color information.
- Grayscale intensity values.
- Contrast-enhanced image features.
- Frangi filter responses.
- Edge-related information.
- Hu image moments.

Feature extraction helps transform image information into numerical representations suitable for machine learning.

### 4. Random Forest Classification

A Random Forest classifier is implemented to perform pixel-level classification.

The algorithm uses extracted image features to distinguish blood vessel pixels from background pixels.

According to the experiment documented in the notebook:

- The training dataset contained over **5.1 million pixel samples**.
- The test dataset contained over **2.8 million pixel samples**.
- Each pixel was represented using a combination of image-derived features.

The workflow includes preparing feature matrices, training the classifier, generating predictions, and reconstructing the predicted vessel masks.

Predicted segmentations are compared with reference annotations to investigate classification performance.

### 5. Convolutional Neural Network (CNN)

The project also implements a Convolutional Neural Network using TensorFlow and Keras.

The model is designed to learn spatial patterns associated with retinal blood vessels.

The documented architecture includes:

- An input representation with eight feature channels.
- Two convolutional layers.
- Dropout regularization.
- An output layer for pixel-level classification.

Training uses the Adam optimizer and an EarlyStopping mechanism.

The CNN generates segmentation predictions that can be compared with the results of traditional image processing and Random Forest classification.

## Results and Evaluation

The project generates several types of output for visual inspection and comparison:

- RGB channel images.
- Grayscale images.
- CLAHE-enhanced images.
- Frangi-filtered images.
- Binary threshold segmentation masks.
- Random Forest predictions.
- CNN predictions.
- Error maps showing differences between predicted and reference masks.

The experiments highlight the strengths and limitations of each approach.

**Key observations:**

- The green channel generally provides better vessel visibility than the red and blue channels.
- CLAHE improves local contrast but may also amplify image noise.
- Frangi filtering enhances vessel-like structures and can benefit from contrast enhancement.
- Fixed-threshold segmentation is sensitive to image characteristics and provides inconsistent results.
- Machine learning methods allow more complex combinations of image features than simple thresholding.
- CNN-based segmentation provides an alternative approach based on learned spatial patterns.

The repository documents experimental methods and results rather than a clinically validated segmentation system.

## Technologies

**Programming Language**
- Python

**Image Processing**
- OpenCV
- Pillow (PIL)
- scikit-image
- NumPy

**Machine Learning**
- scikit-learn
- Random Forest

**Deep Learning**
- TensorFlow
- Keras

**Visualization and Utilities**
- Matplotlib
- Jupyter Notebook
- Joblib


## Project Structure

The main implementation is provided as a Jupyter Notebook, while the PDF contains the original experimental results, visualizations, and evaluation.

```text
medical-image-analysis/
├── Naczynia_w4_clean.ipynb
├── Naczynia_w4.pdf
├── examples/
│   ├── healthy_04_h/
│   ├── diabetic_retinopathy_08_dr/
│   └── README.md
└── README.md
```

The notebook contains the implementation without saved execution outputs to reduce its file size.

The PDF preserves the original experimental results, while the `examples/` directory contains selected images illustrating preprocessing, vessel segmentation, model predictions, and error analysis.

Large trained models and intermediate datasets are excluded from this portfolio version.


## Running the Project

### Requirements

- Python 3
- Jupyter Notebook or JupyterLab
- NumPy
- OpenCV
- Pillow
- scikit-image
- scikit-learn
- TensorFlow
- Matplotlib
- Joblib

Install the main dependencies:

```bash
pip install notebook numpy opencv-python pillow scikit-image scikit-learn tensorflow matplotlib joblib
```

### Execution

1. Download or clone the repository.
2. Install the required Python packages.
3. Open `Naczynia_w4.ipynb` in Jupyter Notebook or JupyterLab.
4. Configure the input image directories and output paths.
5. Provide the required retinal images and reference segmentation masks.
6. Run the notebook cells in the intended order.
7. Examine the generated segmentation masks, predictions, and error maps.

**Note:** The original notebook contains absolute Windows file paths and was developed for a specific local environment. These paths must be adapted before executing the project on another computer.

Some operations also depend on datasets or previously generated files that may not be included in the repository.

## Dataset

The project uses the **High-Resolution Fundus (HRF) dataset**, which contains retinal fundus photographs and corresponding manual vessel annotations.

The dataset provides example images for evaluating segmentation methods.

The original image data is not part of the implementation itself. Redistribution of dataset images should follow the terms established by the dataset providers.

## Limitations

This project was developed for educational and experimental purposes.

Its main limitations include:

- The implementations have not been independently validated for clinical use.
- The dataset and experimental setup are limited in scope.
- The simple threshold method is sensitive to contrast and illumination.
- Random Forest classification can require substantial memory and computational resources because of the large number of pixel samples.
- CNN training depends on available hardware, data preparation, and model configuration.
- Some files and paths are specific to the original development environment.
- Large trained models and intermediate outputs may be excluded from the portfolio version.
- The original experiments have not been independently reproduced in a clean environment.

The project is not intended for medical diagnosis or clinical decision-making.

## Academic Context

**University:** Poznań University of Technology (Politechnika Poznańska)

**Field of Study:** Bioinformatics

**Course:** Medical Informatics

**Project Type:** Academic coursework

The project provided practical experience in medical image processing, feature engineering, machine learning, deep learning, and the evaluation of image segmentation methods.

## Project Status

**Completed academic project — archived for portfolio purposes.**

The project documents the development and evaluation of several computational approaches to retinal blood vessel segmentation.

The original implementations have been preserved to demonstrate the methods and technologies explored during the coursework.

Possible future improvements include more systematic model benchmarking, improved data management, cross-validation, additional segmentation architectures, and a fully reproducible training pipeline.

This project was developed as part of university coursework. 
