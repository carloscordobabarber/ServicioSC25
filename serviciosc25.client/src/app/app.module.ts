import { HttpClientModule } from '@angular/common/http';
import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { CardsComponent } from './cards/cards.component';
import { PaginadorComponent } from './paginador/paginador.component';
import { ContenedorCardsComponent } from './contenedor-cards/contenedor-cards.component';

@NgModule({
  declarations: [
    AppComponent,
    CardsComponent,
    PaginadorComponent,
    ContenedorCardsComponent
  ],
  imports: [
    BrowserModule, HttpClientModule,
    AppRoutingModule
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule { }
