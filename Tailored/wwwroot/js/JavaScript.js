const citySearch = document.getElementById('city-search');
const startDate = document.getElementById('start-date');
const endDate = document.getElementById('end-date');
const numPeople = document.getElementById('num-people');
const searchButton = document.getElementById('search-button');
const resultsContainer = document.querySelector('.results-container');

searchButton.addEventListener('click', () => {
    const city = citySearch.value;
    const checkIn = startDate.value;
    const checkOut = endDate.value;
    const guests = numPeople.value;

    // Ανάκτηση ξενοδοχείων με βάση τα κριτήρια αναζήτησης
    // (π.χ. από API ή από τοπικά δεδομένα)
    fetchHotelData(city, checkIn, checkOut, guests)
        .then(data => {
            // Εμφάνιση των αποτελεσμάτων στη σελίδα
            displayResults(data);
        })
        .catch(error => {
            console.error('Error fetching data:', error);
            // Εμφάνιση μηνύματος λάθους στον χρήστη
        });
});

// Παράδειγμα συνάρτησης για την ανάκτηση ξενοδοχείων (να αντικατασταθεί με την πραγματική υλοποίηση)
function fetchHotelData(city, checkIn, checkOut, guests) {
    // Να αντικατασταθεί με την κλήση του API
    return fetch(`https://api.example.com/hotels?city=${city}&checkIn=${checkIn}&checkOut=${checkOut}&guests=${guests}`)
        .then(response => response.json());
}

// Παράδειγμα συνάρτησης για την εμφάνιση των ξενοδοχείων
function displayResults(hotels) {
    resultsContainer.innerHTML = ''; // Καθαρισμός των προηγούμενων αποτελεσμάτων
    hotels.forEach(hotel => {
        const hotelElement = document.createElement('div');
        hotelElement.innerHTML = `
            <h2>${hotel.name}</h2>
            <p>${hotel.address}</p>
            <p>Price: ${hotel.price}</p>
        `;
        resultsContainer.appendChild(hotelElement);
    });
}

document.getElementById('roomPreferences').addEventListener('submit', function (event) {
    event.preventDefault(); // Ακύρωση της προεπιλεγμένης υποβολής της φόρμας

    // Ανάγνωση των στοιχείων της φόρμας
    const roomName = document.getElementById('roomName').value;
    const roomId = document.getElementById('roomId').value;
    const availability = document.getElementById('availability').value;
    // ... υπόλοιπα χαρακτηριστικά (roomSize, view, breakfast κ.λπ.)

    // Αντικείμενο JavaScript με τα στοιχεία του δωματίου
    const roomData = {
        name: roomName,
        id: roomId,
        available: availability,
        // ... υπόλοιπα χαρακτηριστικά
    };

    // Αποστολή των στοιχείων στον διακομιστή (π.χ. με AJAX ή υποβολή φόρμας)
    // Για παράδειγμα, με το Fetch API:
    fetch('/create-room', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(roomData)
    })
        .then(response => response.json())
        .then(data => {
            // Διαχείριση της απάντησης (π.χ. μήνυμα επιτυχίας, ανακατεύθυνση)
            console.log(data);
        })
        .catch(error => {
            console.error('Error creating room:', error);
            // Εμφάνιση μηνύματος λάθους στον χρήστη
        });
});