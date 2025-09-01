import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, BehaviorSubject } from 'rxjs';
import { Ad, CreateAdRequest, UpdateAdRequest } from '../models/ad.model';

@Injectable({
    providedIn: 'root'
})
export class AdService {
    private apiUrl = 'http://localhost:5110/api/ads';
    private adsSubject = new BehaviorSubject<Ad[]>([]);
    public ads$ = this.adsSubject.asObservable();

    constructor(private http: HttpClient) { }

    getAllAds(): Observable<Ad[]> {
        return this.http.get<Ad[]>(this.apiUrl);
    }

    getAdById(id: number): Observable<Ad> {
        return this.http.get<Ad>(`${this.apiUrl}/${id}`);
    }

    createAd(ad: CreateAdRequest): Observable<Ad> {
        return this.http.post<Ad>(this.apiUrl, ad);
    }

    updateAd(id: number, ad: UpdateAdRequest): Observable<Ad> {
        return this.http.put<Ad>(`${this.apiUrl}/${id}`, ad);
    }

    deleteAd(id: number): Observable<void> {
        return this.http.delete<void>(`${this.apiUrl}/${id}`);
    }

    searchAds(searchTerm?: string, category?: string): Observable<Ad[]> {
        let params = new HttpParams();
        if (searchTerm) {
            params = params.set('searchTerm', searchTerm);
        }
        if (category) {
            params = params.set('category', category);
        }
        return this.http.get<Ad[]>(`${this.apiUrl}/search`, { params });
    }

    getCategories(): Observable<string[]> {
        return this.http.get<string[]>(`${this.apiUrl}/categories`);
    }

    refreshAds(): void {
        this.getAllAds().subscribe(ads => {
            this.adsSubject.next(ads);
        });
    }
}
