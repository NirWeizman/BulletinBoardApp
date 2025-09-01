import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { Ad } from '../../models/ad.model';
import { AdService } from '../../services/ad.service';
import { UtilsService } from '../../services/utils.service';

@Component({
    selector: 'app-ad-list',
    templateUrl: './ad-list.component.html',
    styleUrls: ['./ad-list.component.css']
})
export class AdListComponent implements OnInit {
    ads: Ad[] = [];
    filteredAds: Ad[] = [];
    isLoading: boolean = true;
    error: string = '';

    constructor(
        private adService: AdService,
        private router: Router,
        private utils: UtilsService
    ) { }

    ngOnInit(): void {
        this.loadAds();
    }

    loadAds(): void {
        this.isLoading = true;
        this.error = '';

        this.adService.getAllAds().subscribe({
            next: (ads) => {
                this.ads = ads;
                this.filteredAds = ads;
                this.isLoading = false;
            },
            error: (error) => {
                console.error('Error loading ads:', error);
                this.error = 'Failed to load ads. Please try again later.';
                this.isLoading = false;
            }
        });
    }

    onSearchResults(ads: Ad[]): void {
        this.filteredAds = ads;
    }

    onViewDetails(id: number): void {
        this.router.navigate(['/ads', id]);
    }

    onEdit(id: number): void {
        this.router.navigate(['/ads', id, 'edit']);
    }

    onDelete(id: number): void {
        if (confirm('Are you sure you want to delete this ad?')) {
            this.adService.deleteAd(id).subscribe({
                next: () => {
                    this.loadAds(); // Refresh the list
                },
                error: (error) => {
                    console.error('Error deleting ad:', error);
                    alert('Failed to delete ad. Please try again.');
                }
            });
        }
    }

    formatPrice(price: number): string {
        return this.utils.formatPrice(price);
    }

    formatDate(date: Date): string {
        return this.utils.formatDateShort(date);
    }

    truncateDescription(description: string, maxLength: number = 100): string {
        return this.utils.truncateText(description, maxLength);
    }
}
