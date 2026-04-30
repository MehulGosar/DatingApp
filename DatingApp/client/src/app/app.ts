import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { lastValueFrom } from 'rxjs';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit{
  private http = inject(HttpClient);

  protected readonly title = signal('DatingApp');
  protected members = signal<any>([]);

  // ngOnInit(): void {
  //   this.http.get('https://localhost:7083/api/members').subscribe({
  //     next: (members: any) =>{ console.log(members)
  //       this.members.set(members)
  //     },
  //     error: (error: any) => console.log(error),
  //     complete: () => console.log('Request completed') 
  //   });
  // }

  
  async ngOnInit() {
    this.members.set(await this.getMembers())
    console.log(this.members())
  }

  getMembers(){
    try{
      return lastValueFrom( this.http.get('https://localhost:7083/api/members'));
    }catch(ex)
    {
      console.log(ex)
      throw ex;      
    }
  }
}
