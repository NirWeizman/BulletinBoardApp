import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Ad } from '../../models/ad.model';
import { AdService } from '../../services/ad.service';
import { UtilsService } from '../../services/utils.service';

@Component({
    selector: 'app-ad-detail',
    templateUrl: './ad-detail.component.html',
    styleUrls: ['./ad-detail.component.css']
})
export class AdDetailComponent implements OnInit {
    ad: Ad | null = null;
    isLoading: boolean = true;
    error: string = '';

    constructor(
        private route: ActivatedRoute,
        private router: Router,
        private adService: AdService,
        private utils: UtilsService
    ) { }

    ngOnInit(): void {
        this.loadAd();
    }

    loadAd(): void {
        const id = this.route.snapshot.paramMap.get('id');
        if (id) {
            this.isLoading = true;
            this.error = '';

            this.adService.getAdById(parseInt(id, 10)).subscribe({
                next: (ad) => {
                    this.ad = ad;
                    this.isLoading = false;
                },
                error: (error) => {
                    console.error('Error loading ad:', error);
                    this.error = 'Ad not found or failed to load.';
                    this.isLoading = false;
                }
            });
        } else {
            this.error = 'Invalid ad ID.';
            this.isLoading = false;
        }
    }

    onEdit(): void {
        if (this.ad) {
            this.router.navigate(['/ads', this.ad.id, 'edit']);
        }
    }

    onDelete(): void {
        if (this.ad && confirm('Are you sure you want to delete this ad?')) {
            this.adService.deleteAd(this.ad.id).subscribe({
                next: () => {
                    this.router.navigate(['/ads']);
                },
                error: (error) => {
                    console.error('Error deleting ad:', error);
                    alert('Failed to delete ad. Please try again.');
                }
            });
        }
    }

    onBack(): void {
        this.router.navigate(['/ads']);
    }

    formatPrice(price: number): string {
        return this.utils.formatPrice(price);
    }

    formatDate(date: Date): string {
        return this.utils.formatDate(date);
    }

    copyEmail(): void {
        if (this.ad?.contactEmail) {
            this.utils.copyToClipboard(this.ad.contactEmail).then(() => {
                console.log('Email copied to clipboard');
            });
        }
    }

    copyPhone(): void {
        if (this.ad?.contactPhone) {
            this.utils.copyToClipboard(this.ad.contactPhone).then(() => {
                console.log('Phone copied to clipboard');
            });
        }
    }
}
