import { Component, Input } from '@angular/core';

export interface JobDto {
  id: number;
  title: string;
  description: string;
  salary?: number;
  postedDate: Date;
  location: string;
  company: string;
  jobType: string;
}

@Component({
  selector: 'app-cards',
  templateUrl: './cards.component.html',
  styleUrls: ['./cards.component.css']
})
export class CardsComponent {
  @Input() job!: JobDto;
}
