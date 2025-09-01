import { Component, OnInit, Output, EventEmitter } from '@angular/core';
import { AdService } from '../../services/ad.service';

@Component({
    selector: 'app-search',
    templateUrl: './search.component.html',
    styleUrls: ['./search.component.css']
})
export class SearchComponent implements OnInit {
    @Output() searchResults = new EventEmitter<any>();

    searchTerm: string = '';
    selectedCategory: string = '';
    categories: string[] = [];
    isLoading: boolean = false;

    constructor(private adService: AdService) { }

    ngOnInit(): void {
        this.loadCategories();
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

    onSearch(): void {
        this.isLoading = true;
        this.adService.searchAds(this.searchTerm, this.selectedCategory).subscribe({
            next: (ads) => {
                this.searchResults.emit(ads);
                this.isLoading = false;
            },
            error: (error) => {
                console.error('Error searching ads:', error);
                this.isLoading = false;
            }
        });
    }

    onClear(): void {
        this.searchTerm = '';
        this.selectedCategory = '';
        this.onSearch();
    }
}
