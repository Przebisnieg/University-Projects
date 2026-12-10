# Selected retinal segmentation examples

Two representative test images from the HRF retinal fundus dataset are provided, with corresponding processing and prediction results exported from the original coursework.

- `healthy_04_h/`: healthy example (original filename `04_h`).
- `diabetic_retinopathy_08_dr/`: diabetic retinopathy example (original filename `08_dr`).

Files within each case:
- `original`: input fundus photograph.
- `ground_truth`: manually annotated vessel segmentation (not the field-of-view mask).
- `green_channel`: extracted green channel.
- `clahe`: local contrast enhancement result.
- `frangi`: Frangi filter result.
- `random_forest`: pixel-level Random Forest prediction.
- `cnn`: CNN vessel prediction.
- `rf_error_map`: Random Forest error visualization.
- `cnn_error_map`: CNN error visualization.

The full report `Naczynia_w4.pdf` documents the remaining analysis. The notebook requires the original datasets and local path configuration to run; these samples are for visual presentation and are not a complete training/test dataset.

HRF dataset attribution and redistribution terms should be documented in the root project README.
