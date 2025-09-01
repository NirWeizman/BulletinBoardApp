import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { AdService } from '../../services/ad.service';
import { Ad, CreateAdRequest, UpdateAdRequest } from '../../models/ad.model';

@Component({
    selector: 'app-ad-form',
    templateUrl: './ad-form.component.html',
    styleUrls: ['./ad-form.component.css']
})
export class AdFormComponent implements OnInit {
    adForm: FormGroup;
    isEditMode: boolean = false;
    adId: number | null = null;
    isLoading: boolean = false;
    isSubmitting: boolean = false;
    error: string = '';
    categories: string[] = [];

    constructor(
        private fb: FormBuilder,
        private adService: AdService,
        private route: ActivatedRoute,
        private router: Router
    ) {
        this.adForm = this.createForm();
    }

    ngOnInit(): void {
        this.loadCategories();
        this.checkEditMode();
    }

    createForm(): FormGroup {
        return this.fb.group({
            title: ['', [Validators.required, Validators.maxLength(100)]],
            description: ['', [Validators.required, Validators.maxLength(1000)]],
            category: ['', [Validators.required]],
            price: [0, [Validators.required, Validators.min(0)]],
            contactEmail: ['', [Validators.required, Validators.email]],
            contactPhone: [''],
            location: ['']
        });
    }

    loadCategories(): void {
        this.adService.getCategories().subscribe({
            next: (categories) => {
                this.categories = categories;
            },
            error: (error) => {
                console.error('Error loading categories:', error);
            }
        });
    }

    checkEditMode(): void {
        const id = this.route.snapshot.paramMap.get('id');
        if (id) {
            this.isEditMode = true;
            this.adId = parseInt(id, 10);
            this.loadAdForEdit();
        }
    }

    loadAdForEdit(): void {
        if (this.adId) {
            this.isLoading = true;
            this.adService.getAdById(this.adId).subscribe({
                next: (ad) => {
                    this.populateForm(ad);
                    this.isLoading = false;
                },
                error: (error) => {
                    console.error('Error loading ad:', error);
                    this.error = 'Failed to load ad for editing.';
                    this.isLoading = false;
                }
            });
        }
    }

    populateForm(ad: Ad): void {
        this.adForm.patchValue({
            title: ad.title,
            description: ad.description,
            category: ad.category,
            price: ad.price,
            contactEmail: ad.contactEmail,
            contactPhone: ad.contactPhone || '',
            location: ad.location || ''
        });
    }

    onSubmit(): void {
        if (this.adForm.valid) {
            this.isSubmitting = true;
            this.error = '';

            const formData = this.adForm.value;

            if (this.isEditMode && this.adId) {
                const updateRequest: UpdateAdRequest = formData;
                this.adService.updateAd(this.adId, updateRequest).subscribe({
                    next: (ad) => {
                        this.router.navigate(['/ads', ad.id]);
                    },
                    error: (error) => {
                        console.error('Error updating ad:', error);
                        this.error = 'Failed to update ad. Please try again.';
                        this.isSubmitting = false;
                    }
                });
            } else {
                const createRequest: CreateAdRequest = formData;
                this.adService.createAd(createRequest).subscribe({
                    next: (ad) => {
                        this.router.navigate(['/ads', ad.id]);
                    },
                    error: (error) => {
                        console.error('Error creating ad:', error);
                        this.error = 'Failed to create ad. Please try again.';
                        this.isSubmitting = false;
                    }
                });
            }
        } else {
            this.markFormGroupTouched();
        }
    }

    onCancel(): void {
        if (this.isEditMode && this.adId) {
            this.router.navigate(['/ads', this.adId]);
        } else {
            this.router.navigate(['/ads']);
        }
    }

    markFormGroupTouched(): void {
        Object.keys(this.adForm.controls).forEach(key => {
            const control = this.adForm.get(key);
            control?.markAsTouched();
        });
    }

    isFieldInvalid(fieldName: string): boolean {
        const field = this.adForm.get(fieldName);
        return !!(field && field.invalid && (field.dirty || field.touched));
    }

    getFieldError(fieldName: string): string {
        const field = this.adForm.get(fieldName);
        if (field && field.errors) {
            if (field.errors['required']) {
                return `${fieldName} is required.`;
            }
            if (field.errors['email']) {
                return 'Please enter a valid email address.';
            }
            if (field.errors['min']) {
                return 'Price cannot be negative.';
            }
            if (field.errors['maxlength']) {
                return `${fieldName} is too long.`;
            }
        }
        return '';
    }
}
