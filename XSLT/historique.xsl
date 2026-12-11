<?xml version="1.0" encoding="UTF-8"?>
<xsl:stylesheet version="1.0" 
                xmlns:xsl="http://www.w3.org/1999/XSL/Transform" 
                xmlns:jr="http://www.univ-grenoble-alpes.fr/l3miage/joueur">

    <xsl:output method="xml"/>

    <!--ce template principal cree lelment racine recapitulativ et applique les templates sur chaque element
     jr:partie du joueur-->
    <xsl:template match="/">
        <recapitulatif>
            <xsl:apply-templates select="//jr:partie"/>
        </recapitulatif>
    </xsl:template>

    <!--ce template sapplique sur les elements jr:partie il cree un element partie contenant
    et le pseudo du joueur et la date de la partie et le score obtenu-->
    <xsl:template match="jr:partie">
        <partie>
            <joueur> <xsl:value-of select="//jr:pseudo/text()"/> </joueur>
            <date> <xsl:value-of select="jr:date/text()"/> </date>
            <score> <xsl:value-of select="jr:score/text()"/> </score>
        </partie>
    </xsl:template>

</xsl:stylesheet>