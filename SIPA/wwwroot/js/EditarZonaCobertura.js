

let datos = []
let Puntos = []
let localizacion = []
let isClosed = false;
var mapa;
function initMap() {
    let poly;
    let map;
    isClosed = false;
    var zoom = 10;
    mapa = map;
    map = new google.maps.Map(document.getElementById('map'), {
        zoom: zoom,
        center: new google.maps.LatLng(13.701308, -89.224442),
        panControl: false,
        zoomControl: true,
        scaleControl: true,
        disableDefaultUI: isClosed,
        mapTypeId: google.maps.MapTypeId.ROADMAP
    });
    poly = new google.maps.Polyline({
        map: map,
        path: [],
        strokeColor: '#FF0000',
        strokeOpacity: 1.0,
        strokeWeight: 2
    });

    datos = document.getElementById('LocalizacionZona');
    puntos = datos.value.split(',');
    for (let index = 0; index < puntos.length / 2; ++index) {
        let marker = new google.maps.Marker
            ({
                position: { lat: Number(puntos[index * 2]), lng: Number(puntos[index * 2 + 1]) }
                , draggable: true
            })
        marker.setMap(map);
        localizacion.push(marker)
        var markerIndex = index;

    };


    //dibujando geofence actual
    document.getElementById('geofence').value = datos.value;
    if ($('#geofence').val() != undefined && $('#geofence').val() != null &&
        $('#geofence').val() != '') {
        var data = $('#geofence').val().split(',');
        var path = [];
        for (i = 0; i < data.length / 2; ++i) {
            path.push({
                lat: parseFloat(data[i * 2]),
                lng: parseFloat(data[i * 2 + 1])
            });
        }
        poly = new google.maps.Polygon({
            map: map,
            path: path,
            strokeColor: '#FF0000',
            strokeOpacity: 0.8,
            strokeWeight: 2,
            fillColor: '#FF0000',
            fillOpacity:
                0.35
        });

        !isClosed & google.maps.event.addListener(map, 'click', function (clickEvent) {
            if (isClosed) {
                return;
            }

            var markerIndex = poly.getPath().length;
            var isFirstMarker = markerIndex === 0;
            var marker = new google.maps.Marker({
                map: map,
                position: clickEvent.latLng,
                draggable: true
            });
            localizacion.push(marker);
            console.log(localizacion);

            if (isFirstMarker) {
                google.maps.event.addListener(marker, 'click', function () {
                    if (isClosed) {
                        return;
                    }

                    var path = poly.getPath();
                    poly.setMap(null);
                    poly = new google.maps.Polygon({
                        map: map,
                        path: path,
                        strokeColor: '#FF0000',
                        strokeOpacity: 0.8,
                        strokeWeight: 2,
                        fillColor: '#FF0000',
                        fillOpacity:
                            0.35
                    });

                    isClosed = true;
                    var coords = [];
                    path.forEach(function (coord) {
                        coords.push(coord.lat());
                        coords.push(coord.lng());
                    });
                    document.getElementById('geofence').value = coords.join(',');
                });
            }

            google.maps.event.addListener(marker, 'drag', function (dragEvent) {
                poly.getPath().setAt(markerIndex, dragEvent.latLng);
            });

            poly.getPath().push(clickEvent.latLng);
        });

    }
}

function deleteGeofence() {
    poly.setMap(null);
    setMapOnAll(null);
    poly = new google.maps.Polyline({
        map: map,
        path: [],
        strokeColor: '#FF0000',
        strokeOpacity: 1.0,
        strokeWeight: 2
    });
    isClosed = false;
    document.getElementById('geofence').value = null;
}

function setMapOnAll(map) {
    for (let i = 0; i < localizacion.length; i++) {
        localizacion[i].setMap(map);
    }
}

