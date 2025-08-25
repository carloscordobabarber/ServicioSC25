import { Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { JobDto } from '../cards/cards.component';

@Component({
  selector: 'app-contenedor-cards',
  templateUrl: './contenedor-cards.component.html',
  styleUrls: ['./contenedor-cards.component.css']
})
export class ContenedorCardsComponent implements OnInit {
  jobs: JobDto[] = [];
  page = 1;
  pageSize = 10;
  isLoading = false;

  constructor(private http: HttpClient) {}

  ngOnInit() {
    this.loadJobs();
  }

  loadJobs(page: number = this.page) {
    this.isLoading = true;
    this.http.get<JobDto[]>(`/api/Job?page=${page}&pageSize=${this.pageSize}`)
      .subscribe({
        next: (data) => {
          this.jobs = data;
          this.page = page;
          this.isLoading = false;
        },
        error: () => {
          this.isLoading = false;
        }
      });
  }

  onPageChange(newPage: number) {
    this.loadJobs(newPage);
  }
}
