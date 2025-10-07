function getProducts(){
    var xmlHttp = new XMLHttpRequest();
    xmlHttp.open( "GET", "http://localhost:5231/Products", false );
    xmlHttp.send( null );
    return xmlHttp.responseText;
}