export interface Ad {
    id: number;
    title: string;
    description: string;
    category: string;
    price: number;
    contactEmail: string;
    contactPhone?: string;
    location?: string;
    createdDate: Date;
    updatedDate: Date;
    isActive: boolean;
}

export interface CreateAdRequest {
    title: string;
    description: string;
    category: string;
    price: number;
    contactEmail: string;
    contactPhone?: string;
    location?: string;
}

export interface UpdateAdRequest {
    title: string;
    description: string;
    category: string;
    price: number;
    contactEmail: string;
    contactPhone?: string;
    location?: string;
}
