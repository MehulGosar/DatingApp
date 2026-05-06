import { Component, inject, OnInit, signal } from '@angular/core';
// import { RouterOutlet } from '@angular/router';
import { HttpClient, HttpHeaders  } from '@angular/common/http';
import { lastValueFrom } from 'rxjs';

@Component({
  selector: 'app-root',
  imports: [],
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
        const headers = new HttpHeaders({
  Authorization: `Bearer eyJhbGciOiJIUzUxMiIsInR5cCI6IkpXVCJ9.eyJuYW1laWQiOiI1OTBjNmY2NS1hZTMzLTQwNWUtYWY3ZS1kNmNhMTYzNzMwMGQiLCJlbWFpbCI6ImRhdmVAdGVzdC5jb20iLCJ1bmlxdWVfbmFtZSI6IkRhdmUiLCJuYmYiOjE3NzgwMTExMTAsImV4cCI6MTc3ODYxNTkxMCwiaWF0IjoxNzc4MDExMTEwLCJpc3MiOiJodHRwczovL2xvY2FsaG9zdDo3MDgzIiwiYXVkIjoiaHR0cHM6Ly9sb2NhbGhvc3Q6NzA4MyJ9.7qlenx_sEdr1MDfE2f3_cGp5v81eMJQJlRJhpqdP-uzBMuGpJVQ19ZkJzI2m4FSy2gzlqAAHQgbRzIEp4XIklw`
});

      return lastValueFrom( this.http.get('https://localhost:7083/api/members', { headers }));
    }catch(ex)
    {
      console.log(ex)
      throw ex;      
    }
  }
}
